using System.Collections.Generic;
using UnityEngine;

public class BallSpawnHandler : MonoBehaviour, ISystemInitializer
{
    [SerializeField] private float ballSpawnInterval;
    [SerializeField] private BallItemData ballPrefabData;
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform ballParentTf;
    [SerializeField] private Transform initialPositionTf;
    [SerializeField] private List<Ball> spawnedBallsList;
    [SerializeField] private List<Ball> activatedBallsList;

    private GameManager m_GameManager;
    private Ball m_LastActivatedBall;
    private bool m_CanSpawn = false;
    private float m_BallSpawnInterval;
    private bool m_HasTimerEnded;

    private void OnEnable()
    {
        GameManager.InitSystem += InitSystem;
        GameManager.OnEnableMovement += OnMovementEnabled;
        
        Timer.OnTimerStart += StartSpawning;
        Timer.OnTimerEnd += StopSpawning;
    }

    private void OnDisable()
    {
        GameManager.InitSystem -= InitSystem;
        GameManager.OnEnableMovement -= OnMovementEnabled;
        
        Timer.OnTimerStart -= StartSpawning;
        Timer.OnTimerEnd -= StopSpawning;
    }

    private void Update()
    {
        CheckToSpawnBall();
        CheckToActivateBallAfterSpawning();
    }

    public void InitSystem()
    {
        m_GameManager = FindObjectOfType<GameManager>();

        if (!ballParentTf)
        {
            Debug.LogError("Ball Parent Transform Was Not Attached");
        }

        if (!initialPositionTf)
        {
            Debug.LogError("Initial Position Transform Was Not Attached");
        }

        m_BallSpawnInterval = ballSpawnInterval;
        spawnedBallsList = new List<Ball>();
        activatedBallsList = new List<Ball>();
    }

    public void OnBallReachedEnd(Ball ballThatReachedEnd)
    {
        DeActivateBall(ballThatReachedEnd);
        if (activatedBallsList.Count == 0)
        {
            m_GameManager.OnAllBallsDestroyed();
        }
    }

    public void OnBallRemoved(Ball ballRemoved)
    {
        DeActivateBall(ballRemoved);
        if (activatedBallsList.Count == 0)
        {
            if (m_HasTimerEnded)
            {
                m_GameManager.OnAllBallsDestroyed();
            }
        }
    }

    #region Ball Spawning Part

    private void CheckToSpawnBall()
    {
        if (!m_CanSpawn || m_GameManager.isGameEnd || m_HasTimerEnded || m_GameManager.isEndReached)
        {
            return;
        }

        if (m_BallSpawnInterval > 0)
        {
            m_BallSpawnInterval -= Time.deltaTime;
            return;
        }

        m_BallSpawnInterval = ballSpawnInterval;
        SpawnBall();
    }

    private void StartSpawning()
    {
        m_CanSpawn = true;
        m_HasTimerEnded = false;
    }

    private void StopSpawning()
    {
        m_HasTimerEnded = true;
        m_CanSpawn = false;
    }

    private void SpawnBall()
    {
        GameObject ballGo = Instantiate(ballPrefab, ballParentTf);
        ballGo.transform.position = initialPositionTf.position;
        
        Ball ball = ballGo.GetComponent<Ball>();
        ball.InitBall(m_GameManager.GetCurrentPath(), m_GameManager.GetBallMovementSpeed(), this);
        spawnedBallsList.Add(ball);
        
        ballGo.SetActive(false);
    }

    public void GetSpawnedBallOfType(BallType spawnedBallType, out Ball spawnedBall)
    {
        GetSpawnedBall(out spawnedBall);
        spawnedBall.SetBallType(spawnedBallType, ballPrefabData.GetBallColorFromType(spawnedBallType));
    }

    private void GetSpawnedBall(out Ball spawnedBall)
    {
        if (spawnedBallsList.Count <= 0)
        {
            SpawnBall();
        }

        spawnedBall = spawnedBallsList[0];
        spawnedBallsList.RemoveAt(0);
    }

    #endregion

    #region Ball Activating Part
    
    private void CheckToActivateBallAfterSpawning()
    {
        if (m_LastActivatedBall)
        {
            if (Mathf.Abs(m_LastActivatedBall.GetDistanceTravelled() - 1f) > 0.05f)
            {
                return;
            }
        }
        
        ActivateBallAfterSpawning();
    }

    //This Method is Used For Enabling the Ball and Its Movement
    //This is Used In Tandem With Spawn
    //Do not Use This For Anything Else
    private void ActivateBallAfterSpawning()
    {
        if (!m_CanSpawn || m_GameManager.isGameEnd || m_HasTimerEnded || m_GameManager.isEndReached)
        {
            return;
        }
        
        GetSpawnedBall(out Ball ballToActivate);
        
        BallType ballType = ballPrefabData.GetRandomBallType();
        ballToActivate.SetBallType(ballType, ballPrefabData.GetBallColorFromType(ballType));
        
        float distanceToActivateBallAt = 0f;
        
        if (m_LastActivatedBall)
        {
            distanceToActivateBallAt = Mathf.Max(0f, m_LastActivatedBall.GetDistanceTravelled() - 1f);
            m_LastActivatedBall.prevAttachedBall = ballToActivate;
        }
        
        ballToActivate.nextAttachedBall = m_LastActivatedBall;
        ActivateBall(ballToActivate, distanceToActivateBallAt);
        m_LastActivatedBall = ballToActivate;
    }

    public void ActivateBall(Ball ballToActivate, float distanceToActivateBallAt, float scaleDuration = 0f, bool enableMovementOnActivation = true)
    {
        ballToActivate.ActivateBall(distanceToActivateBallAt, m_GameManager.GetCurrentSpeedMultiplier(), scaleDuration, enableMovementOnActivation);
        activatedBallsList.Add(ballToActivate);
        
        ballToActivate.gameObject.SetActive(true);
    }

    private void DeActivateBall(Ball ballToDeActivate)
    {
        if (!activatedBallsList.Contains(ballToDeActivate))
        {
            Debug.LogError("Cannot Track The Ball In Activated List");
            return;
        }
        
        ballToDeActivate.DeActivateBall();
        ballToDeActivate.gameObject.SetActive(false);
        
        activatedBallsList.Remove(ballToDeActivate);
        spawnedBallsList.Add(ballToDeActivate);
    }
    
    #endregion

    #region Ball Hit Part

    private void OnMovementEnabled(bool movementEnabled)
    {
        m_CanSpawn = movementEnabled;
    }

    #endregion

#if UNITY_EDITOR

    [ContextMenu("Spawn A Ball")]
    public void TestSpawnBall()
    {
        SpawnBall();
    }

    [ContextMenu("Enable Spawning Ball")]
    public void TestEnableSpawning()
    {
        m_CanSpawn = !m_CanSpawn;
    }
    
#endif
}
