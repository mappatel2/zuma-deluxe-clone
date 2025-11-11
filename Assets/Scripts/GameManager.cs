using System;
using UnityEngine;
using PathCreation;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float ballMovementSpeed;
    [SerializeField] private PathCreator fallBackPathCreatorPrefab;

    [SerializeField] private PathCreator[] paths;
    private PathCreator m_CurrentPathCreator;
    
    public bool canShoot { get; private set; }
    public bool isGameEnd { get; private set; }
    public bool isEndReached { get; private set; }
    public static bool isPartEndReached { get; private set; }
    
    public static event Action<float> UpdateBallSpeedMultiplier;
    public static event Action<bool> OnEnableMovement;
    public static event Action InitSystem;
    public static event Action<bool> OnGameEnd;

    private float m_CurrentSpeedMultiplier;
    
    private void OnEnable()
    {
        ShootingBall.OnBallHit += OnBallHit;
        Ball.OnBallReachedEnd += OnEndReached;
        Ball.OnPartCompleteFlagRaise += OnPartComplete;
    }
    
    private void Start()
    {
        canShoot = true;
        isGameEnd = false;
        isEndReached = false;
        isPartEndReached = false;
        m_CurrentSpeedMultiplier = 1f;

        if (paths == null)
        {
            Debug.LogError("Issue With Paths Array");
            return;
        }

        if (paths.Length == 0)
        {
            Debug.LogError("No Paths Have Been Populated, Please Check");
        }

        int randomPathIndex = Random.Range(0, paths.Length);
        GameObject pathCreatorGo = Instantiate(paths[randomPathIndex].gameObject);
        pathCreatorGo.transform.position = Vector3.zero;
        m_CurrentPathCreator = pathCreatorGo.GetComponent<PathCreator>();
        
        InitSystem?.Invoke();
    }

    private void OnDisable()
    {
        ShootingBall.OnBallHit -= OnBallHit;
        Ball.OnBallReachedEnd -= OnEndReached;
        Ball.OnPartCompleteFlagRaise -= OnPartComplete;
    }

    private void OnBallHit(ShootingBallHitData _)
    {
        OnEnableMovement?.Invoke(false);
    }

    public void EnableBallMovement(bool enableMovement)
    {
        canShoot = enableMovement;
        OnEnableMovement?.Invoke(enableMovement);
    }

    public void OnBallInsertComplete()
    {
        canShoot = true;
        EnableBallMovement(true);
    }

    public void OnBallRemoveComplete()
    {
        canShoot = true;
        EnableBallMovement(true);
    }

    private void OnPartComplete()
    {
        isPartEndReached = !isPartEndReached;
        m_CurrentSpeedMultiplier = isPartEndReached ? 0.5f : 1f;
        UpdateBallSpeedMultiplier?.Invoke(m_CurrentSpeedMultiplier);
    }

    private void OnEndReached()
    {
        if (isEndReached)
        {
            return;
        }

        isEndReached = true;
        canShoot = false;
        m_CurrentSpeedMultiplier = 4f;
        UpdateBallSpeedMultiplier?.Invoke(m_CurrentSpeedMultiplier);
    }

    public void OnAllBallsDestroyed()
    {
        isGameEnd = true;
        
        //Losing Cause
        if (isEndReached)
        {
            Debug.Log("You Lost");
            OnGameEnd?.Invoke(false);
            return;
        }
        
        canShoot = false;
        OnGameEnd?.Invoke(true);
        Debug.Log("Yayy!!, You Won");
    }

    public float GetCurrentSpeedMultiplier()
    {
        return m_CurrentSpeedMultiplier;
    }

    public float GetBallMovementSpeed()
    {
        return ballMovementSpeed;
    }

    public VertexPath GetCurrentPath()
    {
        if (!m_CurrentPathCreator)
        {
            Debug.LogError("No Path Creator Found");
            GameObject pathCreatorGo = Instantiate(fallBackPathCreatorPrefab.gameObject);
            pathCreatorGo.transform.position = Vector3.zero;
            m_CurrentPathCreator = pathCreatorGo.GetComponent<PathCreator>();
        }
        
        return m_CurrentPathCreator.path;
    }
    
#if UNITY_EDITOR

    [ContextMenu("Start Ball Movement")]
    public void StartBallMovement()
    {
        EnableBallMovement(true);
    }

    [ContextMenu("Stop Ball Movement")]
    public void StopBallMovement()
    {
        EnableBallMovement(false);
    }
    
#endif
}
