using System.Collections;
using DG.Tweening;
using UnityEngine;

public class BallInsertHandler : MonoBehaviour
{
    private const float k_TimeToMoveBallAhead = 0.15f;
    
    private BallSpawnHandler m_BallSpawnHandler;
    private MatchHandler m_MatchHandler;
    private GameManager m_GameManager;

    private void OnEnable()
    {
        ShootingBall.OnBallHit += InsertBall;
    }

    private void Start()
    {
        m_MatchHandler = FindObjectOfType<MatchHandler>();
        m_BallSpawnHandler = FindObjectOfType<BallSpawnHandler>();
        m_GameManager = FindObjectOfType<GameManager>();
    }

    private void OnDisable()
    {
        ShootingBall.OnBallHit -= InsertBall;
    }
    
    private void InsertBall(ShootingBallHitData shootingBallHitData)
    {
        Ball firstBallHit = shootingBallHitData.firstBallHit;
        Ball secondBallHit = shootingBallHitData.secondBallHit;
        BallType ballTypeOfShootingBall = shootingBallHitData.ballType;
        Vector2 shootingBallPosition = shootingBallHitData.shootingBallPosition;

        m_BallSpawnHandler.GetSpawnedBallOfType(ballTypeOfShootingBall, out Ball ballToInsert);

        if (firstBallHit && secondBallHit)
        {
            if (firstBallHit.GetDistanceTravelled() < secondBallHit.GetDistanceTravelled())
            {
                AddBallAfterBallHit(firstBallHit, ref ballToInsert);
            }
            else
            {
                AddBallAfterBallHit(secondBallHit, ref ballToInsert);
            }

            return;
        }
        
        if (!firstBallHit && !secondBallHit)
        {
            Debug.LogError("This Should Never Be Null");
            return;
        }

        Ball ballToCheckHitAt = (firstBallHit) ? firstBallHit : secondBallHit;
        Vector2 possibleNextBallPosition = ballToCheckHitAt.GetPossibleNextBallPosition();
        Vector2 possiblePrevBallPosition = ballToCheckHitAt.GetPossiblePrevBallPosition();

        float distanceFromNextBall = Vector2.Distance(possibleNextBallPosition, shootingBallPosition);
        float distanceFromPrevBall = Vector2.Distance(possiblePrevBallPosition, shootingBallPosition);

        if (distanceFromPrevBall < distanceFromNextBall)
        {
            AddBallBehindBallHit(ballToCheckHitAt, ref ballToInsert);
        }
        else
        {
            AddBallAfterBallHit(ballToCheckHitAt, ref ballToInsert);
        }
    }

    private void AddBallAfterBallHit(Ball currentBall, ref Ball ballToInsert)
    {
        Ball nextBall = currentBall.nextAttachedBall;
        currentBall.nextAttachedBall = ballToInsert;
        
        //We set the Previous Attached Ball For The Ball After Current Ball which will be the ball we are trying to insert
        if (nextBall)
        {
            nextBall.prevAttachedBall = ballToInsert;
        }
        
        ballToInsert.nextAttachedBall = nextBall;
        ballToInsert.prevAttachedBall = currentBall;

        ballToInsert.CheckForBallChain(addedAfterBallHit: true);

        float distanceToActivateNewBallAt = currentBall.GetDistanceTravelled() + 1f;
        m_BallSpawnHandler.ActivateBall(ballToInsert, distanceToActivateNewBallAt, k_TimeToMoveBallAhead, false);
        
        //Debug.Break();
        
        MoveBallsAhead(ballToInsert, distanceToActivateNewBallAt);
    }

    private void AddBallBehindBallHit(Ball currentBall, ref Ball ballToInsert)
    {
        Ball prevBall = currentBall.prevAttachedBall;
        
        currentBall.prevAttachedBall = ballToInsert;
        if (prevBall)
        {
            //If Inserting Ball At the End of Original chain then Next Ball Is Null
            prevBall.nextAttachedBall = ballToInsert;
        }
        
        ballToInsert.nextAttachedBall = currentBall;
        ballToInsert.prevAttachedBall = prevBall;
        
        ballToInsert.CheckForBallChain(addedAfterBallHit: false);
        
        float distanceToActivateNewBallAt = currentBall.GetDistanceTravelled();
        
        m_BallSpawnHandler.ActivateBall(ballToInsert, distanceToActivateNewBallAt, k_TimeToMoveBallAhead, false);
        
        MoveBallsAhead(ballToInsert, distanceToActivateNewBallAt);
    }

    private void MoveBallsAhead(Ball insertedBall, float distanceOfInsertedBall)
    {
        int loopBreaker = 3000;
        float moveEnableTimer = 0.25f;

        Ball currentBall = insertedBall.nextAttachedBall;

        if (!currentBall)
        {
            StartCoroutine(CheckForMatch(insertedBall, moveEnableTimer));
            return;
        }

        float distanceOfPreviousBall = distanceOfInsertedBall;
        
        while (currentBall && loopBreaker > 0)
        {
            if (currentBall.IsPartOfBallChain())
            {
                float distanceFromPrevBall = Mathf.Abs(currentBall.GetDistanceTravelled() - distanceOfPreviousBall);
                if (distanceFromPrevBall > 1f)
                {
                    break;
                }
            }

            float distanceToMoveTo = distanceOfPreviousBall + 1f;
            currentBall.MoveTo(distanceToMoveTo, Ease.OutQuad, k_TimeToMoveBallAhead);
            currentBall = currentBall.nextAttachedBall;
            distanceOfPreviousBall = distanceToMoveTo;
            moveEnableTimer = k_TimeToMoveBallAhead;
            loopBreaker--;
        }

        StartCoroutine(CheckForMatch(insertedBall, moveEnableTimer));

        if (loopBreaker <= 0)
        {
            Debug.LogError("Potential Infinite While Loop in Ball Insert Handler");
        }
    }

    private IEnumerator CheckForMatch(Ball insertedBall, float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        if (!m_MatchHandler.CheckForMatch(insertedBall))
        {
            m_GameManager.OnBallInsertComplete();
        }
    }
}
