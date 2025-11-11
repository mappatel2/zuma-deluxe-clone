using System;
using DG.Tweening;
using UnityEngine;
using PathCreation;

public class Ball : MonoBehaviour
{
    [SerializeField] private BallType ballType;
    [SerializeField] private Ball nextBall;
    [SerializeField] private Ball prevBall;
    [SerializeField] private float distanceFromNextBall;
    [SerializeField] private float distanceFromPrevBall;
    [SerializeField] private MeshRenderer ballMeshRenderer;

    private BallSpawnHandler m_BallSpawnHandler;
    private BallMovement m_BallMovement;
    private Vector3 m_InitialScale;
    private Collider2D m_Collider2D;

    public static event Action OnBallReachedEnd;
    public static Action OnPartCompleteFlagRaise;
    
    private static int s_ColorPropertyId = Shader.PropertyToID("_Color");
    
    public Ball nextAttachedBall
    {
        get => nextBall;
        set => nextBall = value;
    }
    
    public Ball prevAttachedBall
    {
        get => prevBall;
        set => prevBall = value;
    }

    public BallChain ballChain { get; set; }

    public void InitBall(VertexPath path, float movementSpeed, BallSpawnHandler ballSpawnHandler)
    {
        m_BallSpawnHandler = ballSpawnHandler;
        m_InitialScale = transform.localScale;
        m_BallMovement = GetComponent<BallMovement>();
        m_Collider2D = GetComponent<Collider2D>();
        m_BallMovement.InitMovement(this, path, movementSpeed);
    }

    public void SetBallType(BallType ballTypeParam, Color ballColor)
    {
        ballType = ballTypeParam;
        ballMeshRenderer.material.SetColor(s_ColorPropertyId, ballColor);
        gameObject.name = $"{ballType.ToString()}_Ball";
    }

    public void ActivateBall(float distance, float currentSpeedMultiplier, float scaleDuration = 0f, bool enableMovement = true)
    {
        if (scaleDuration == 0f)
        {
            transform.localScale = m_InitialScale;
        }
        else
        {
            transform.localScale = Vector3.zero;
            transform.DOScale(m_InitialScale, scaleDuration);
        }
        
        m_BallMovement.ActivateMovement(distance, currentSpeedMultiplier, enableMovement);
    }

    public void DeActivateBall()
    {
        transform.localScale = Vector3.zero;
        
        nextAttachedBall = null;
        prevAttachedBall = null;
        ballChain = null;

        m_BallMovement.ResetData();
    }

    public void MoveBy(float distance)
    {
        m_BallMovement.MoveBy(distance);
    }

    public void MoveTo(float distance, Ease easeFunction = Ease.Linear, float moveDuration = 0f, Action onMoveComplete = null)
    {
        m_BallMovement.MoveTo(distance, easeFunction, moveDuration, onMoveComplete);
    }

    public void OnReachedEnd(bool raiseEvent = false)
    {
        if (raiseEvent)
        {
            OnBallReachedEnd?.Invoke();
        }
        m_BallSpawnHandler.OnBallReachedEnd(this);
    }

    public void OnBallRemoved()
    {
        RemoveBallFromChain();
        m_BallSpawnHandler.OnBallRemoved(this);
    }

    public void RemoveBallFromChain()
    {
        if (!IsPartOfBallChain())
        {
            return;
        }
        
        ballChain.RemoveBallFromChain(this);
        ballChain = null;
    }

    public void CheckForBallChain(bool addedAfterBallHit)
    {
        //Trying To Add The Ball To The End of the Chain
        if (!nextBall && prevBall)
        {
            ballChain = prevBall.ballChain;
        }

        if (nextBall && prevBall)
        {
            //Trying to Add Ball In Between A Chain
            if (nextBall.ballChain == prevBall.ballChain)
            {
                ballChain = nextBall.ballChain;
            }

            //Previous Ball Is Head of Original Chain
            if (!prevBall.IsPartOfBallChain() && nextBall.IsPartOfBallChain())
            {
                if (!addedAfterBallHit)
                {
                    ballChain = nextBall.ballChain;
                }
                else
                {
                    ballChain = prevBall.ballChain;
                }
            }

            //Both Previous and Next Balls Belong to Different Chains
            if (prevBall.IsPartOfBallChain() && nextBall.IsPartOfBallChain())
            {
                if (prevBall.ballChain != nextBall.ballChain)
                {
                    if (addedAfterBallHit)
                    {
                        ballChain = prevBall.ballChain;
                    }
                    else
                    {
                        ballChain = nextBall.ballChain;
                    }
                }
            }
        }

        if (ballChain?.ballsInChain != null)
        {
            ballChain.AddBallToChain(this);
        }

        //Debug.Break();
    }

    public bool IsPartOfBallChain()
    {
        if (ballChain == null)
        {
            return false;
        }

        if (ballChain != null)
        {
            if (ballChain.ballsInChain == null)
            {
                return false;
            }
            
            if (ballChain.ballsInChain.Count == 0)
            {
                return false;
            }
        }

        return true;
    }

    public void EnableCollider(bool enable)
    {
        m_Collider2D.enabled = enable;
    }

    public Vector2 GetPossibleNextBallPosition()
    {
        return m_BallMovement.GetPossibleNextBallPosition();
    }

    public Vector2 GetPossiblePrevBallPosition()
    {
        return m_BallMovement.GetPossiblePreviousBallPosition();
    }

    public float GetDistanceTravelled()
    {
        return m_BallMovement.GetDistanceTravelled();
    }

    public BallType GetBallType()
    {
        return ballType;
    }
}