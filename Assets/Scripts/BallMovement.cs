using UnityEngine;
using DG.Tweening;
using PathCreation;

public class BallMovement : MonoBehaviour
{
    [SerializeField] private float distanceTravelled;
    
    private float m_MovementSpeed;
    private float m_DeltaDistance;
    private VertexPath m_CurrentPath;
    private Ball m_Ball;
    private float m_CurrentBallSpeedMultiplier = 1f;
    private bool m_CanMove;
    private bool m_ReachedAtEnd;
    private float m_TotalDistanceToEnd;
    private EndOfPathInstruction m_EndOfPathInstruction;
    
    private void OnEnable()
    {
        GameManager.UpdateBallSpeedMultiplier += UpdateBallSpeedMultiplier;
        GameManager.OnEnableMovement += EnableBallMovement;
    }
    
    private void Update()
    {
        if (!m_CanMove)
        {
            return;
        }
        
        if (m_Ball.IsPartOfBallChain())
        {
            CheckForEnd();
            return;
        }

        if (m_CurrentPath == null)
        {
            Debug.LogError("There is No Path Currently Found To Move Along On");
            return;
        }

        if (m_ReachedAtEnd)
        {
            return;
        }

        m_DeltaDistance = m_MovementSpeed * m_CurrentBallSpeedMultiplier * Time.deltaTime;
        MoveBy(m_DeltaDistance);

        CheckForEnd();
    }

    private void OnDisable()
    {
        GameManager.UpdateBallSpeedMultiplier -= UpdateBallSpeedMultiplier;
        GameManager.OnEnableMovement -= EnableBallMovement;
    }

    public void InitMovement(Ball ball, VertexPath path, float movementSpeed)
    {
        m_Ball = ball;
        m_CurrentPath = path;
        m_MovementSpeed = movementSpeed;
        m_EndOfPathInstruction = EndOfPathInstruction.Stop;
        m_TotalDistanceToEnd = m_CurrentPath.length;

        if (m_CurrentPath == null)
        {
            Debug.LogError("Current Path is Not Attached to GameManager");
        }
    }

    public void ActivateMovement(float startDistance, float currentSpeedMultiplier, bool enableMovement = true)
    {
        distanceTravelled = startDistance;
        if (m_CurrentPath != null)
        {
            transform.position = m_CurrentPath.GetPointAtDistance(distanceTravelled);
        }

        m_CurrentBallSpeedMultiplier = currentSpeedMultiplier;
        m_ReachedAtEnd = false;
        m_CanMove = enableMovement;
    }
    
    private void EnableBallMovement(bool enableMovement)
    {
        m_CanMove = enableMovement;
    }

    public void MoveBy(float distanceToAdd)
    {
        distanceTravelled += distanceToAdd;
        transform.position = m_CurrentPath.GetPointAtDistance(distanceTravelled, m_EndOfPathInstruction);
    }

    public void MoveTo(float distanceToMoveTo, Ease easeFunction = Ease.Linear, float moveDuration = 0f, System.Action onMoveComplete = null)
    {
        Vector3 pointToMoveTo = m_CurrentPath.GetPointAtDistance(distanceToMoveTo, m_EndOfPathInstruction);
        
        if (moveDuration > 0f)
        {
            transform.DOMove(pointToMoveTo, moveDuration).SetEase(easeFunction).OnComplete(() =>
            {
                distanceTravelled = distanceToMoveTo;
                onMoveComplete?.Invoke();
            });

            return;
        }
        
        distanceTravelled = distanceToMoveTo;
        transform.position = pointToMoveTo;
    }

    private void UpdateBallSpeedMultiplier(float speedMultiplier)
    {
        if (Mathf.Abs(m_CurrentBallSpeedMultiplier - speedMultiplier) < 0.005f)
        {
            return;
        }

        DOTween.To(() => m_CurrentBallSpeedMultiplier,
            currentMultiplierValue => m_CurrentBallSpeedMultiplier = currentMultiplierValue,
            speedMultiplier, 0.25f);
    }

    private void CheckForEnd()
    {
        if (distanceTravelled >= m_TotalDistanceToEnd * 0.75f)
        {
            //Stop Spawning and Allow Shooting
            if (distanceTravelled >= m_TotalDistanceToEnd)
            {
                bool raiseEvent = !m_Ball.nextAttachedBall;
                m_Ball.OnReachedEnd(raiseEvent);
                return;
            }

            if (!m_Ball.nextAttachedBall)
            {
                if (!GameManager.isPartEndReached)
                {
                    Ball.OnPartCompleteFlagRaise?.Invoke();
                }
            }
        }
        else
        {
            if (!m_Ball.nextAttachedBall)
            {
                if (GameManager.isPartEndReached)
                {
                    Ball.OnPartCompleteFlagRaise?.Invoke();
                }
            }
        }
    }

    public void ResetData()
    {
        m_ReachedAtEnd = false;
        m_CanMove = false;
        distanceTravelled = 0f;
        transform.position = m_CurrentPath.GetPointAtDistance(distanceTravelled, m_EndOfPathInstruction);
    }

    public Vector2 GetPossibleNextBallPosition()
    {
        return m_CurrentPath.GetPointAtDistance(distanceTravelled + 1f);
    }
    
    public Vector2 GetPossiblePreviousBallPosition()
    {
        return m_CurrentPath.GetPointAtDistance(distanceTravelled - 1f);
    }

    public float GetDistanceTravelled()
    {
        return distanceTravelled;
    }
    
#if UNITY_EDITOR

    [Space(32)]
    [Header("Testing Only ---------------->")]
    [SerializeField] private float dummySpeedMultiplier = 2f;

    [ContextMenu("Enable Ball Movement")]
    public void TestEnableBallMovement()
    {
        Invoke(nameof(_TestEnableMovement), 1f);
    }

    private void _TestEnableMovement()
    {
        m_CanMove = !m_CanMove;
        EnableBallMovement(m_CanMove);
    }
    
    [ContextMenu("Update Ball Speed Multiplier")]
    public void TestUpdateBallSpeedMultiplier()
    {
        UpdateBallSpeedMultiplier(dummySpeedMultiplier);
    }

#endif
}
