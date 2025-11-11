using System;
using System.Collections.Generic;
using UnityEngine;

public class MatchHandler : MonoBehaviour
{
    public static event Action<List<Ball>> OnMatchSuccess;
    
    public bool CheckForMatch(Ball ballHit)
    {
        if (!CanMakeMatch(ballHit))
        {
            //We Will fix A Ball In Between the Ball That is Hit and The Ball Next to it in the Queue
            Debug.Log("Match Failed");
            // OnMatchFailed?.Invoke(ballHit);
            return false;
        }
        
        Debug.Log("Match Success");
        //We Send the List of Balls That We Want To Destroy On Successful Match
        RemoveBallsOnSuccessfulMatch(ballHit);
        return true;
    }
    
    private bool CanMakeMatch(Ball ballToStartCheckAt)
    {
        BallType currentBallType = ballToStartCheckAt.GetBallType();

        Ball currentBall = ballToStartCheckAt;
        Ball prevBallAttached = ballToStartCheckAt.prevAttachedBall;
        Ball nextBallAttached = ballToStartCheckAt.nextAttachedBall;

        //We Add Current Ball
        int prevBallCount = 0;
        int loopBreaker;

        if (prevBallAttached)
        {
            loopBreaker = 3000;
            while (prevBallAttached.GetBallType() == currentBallType && loopBreaker > 0)
            {
                if (currentBall.ballChain != prevBallAttached.ballChain)
                {
                    break;
                }
                
                //If Previous Ball Is Similar to Current Ball We Increment Ball Count
                prevBallCount++;

                currentBall = prevBallAttached;
                prevBallAttached = prevBallAttached.prevAttachedBall;
                
                if (!prevBallAttached)
                {
                    break;
                }
                
                loopBreaker--;
            }

            if (loopBreaker <= 0)
            {
                Debug.LogError("Possible Infinite Loop, Please Check Match Handler Code For Previous Ball Attached");
                return false;
            }
        }

        int nextBallCount = 0;
        currentBall = ballToStartCheckAt;
        
        if (nextBallAttached)
        {
            loopBreaker = 3000;
            while (nextBallAttached.GetBallType() == currentBallType && loopBreaker > 0)
            {
                if (currentBall.ballChain != nextBallAttached.ballChain)
                {
                    break;
                }
                
                //If Next Ball Is Similar to Current Ball We Increment Ball Count
                nextBallCount++;

                currentBall = nextBallAttached;
                nextBallAttached = nextBallAttached.nextAttachedBall;
                
                if (!nextBallAttached)
                {
                    break;
                }
                
                loopBreaker--;
            }

            if (loopBreaker <= 0)
            {
                Debug.LogError("Possible Infinite Loop, Please Check Match Handler Code For Next Ball Attached");
                return false;
            }
        }

        if (prevBallCount + nextBallCount + 1 < 3)
        {
            return false;
        }

        return true;
    }

    public void RemoveBallsOnSuccessfulMatch(Ball ballHit)
    {
        Debug.Log($"Starting To Remove Balls On Successful Match");
        
        BallType currentBallType = ballHit.GetBallType();
        Ball prevBallAttached = ballHit.prevAttachedBall;
        Ball nextBallAttached = ballHit.nextAttachedBall;
        
        List<Ball> prevBallsToRemove = new List<Ball>();
        List<Ball> nextBallsToRemove = new List<Ball>();
        List<Ball> allBallsToRemove = new List<Ball>();
        
        int loopBreaker;
        
        if (prevBallAttached)
        {
            loopBreaker = 3000;
            while (prevBallAttached.GetBallType() == currentBallType && loopBreaker > 0)
            {
                if (prevBallsToRemove.Contains(prevBallAttached))
                {
                    Debug.LogError("Please Check Code Once");
                    return;
                }
        
                prevBallsToRemove.Add(prevBallAttached);
                prevBallAttached = prevBallAttached.prevAttachedBall;
                
                if (!prevBallAttached)
                {
                    break;
                }
                
                loopBreaker--;
            }

            if (loopBreaker <= 0)
            {
                Debug.LogError("Possible Infinite Loop, Please Check Match Handler Code For Previous Ball Attached");
                return;
            }
        }
        
        if (nextBallAttached)
        {
            loopBreaker = 3000;
            while (nextBallAttached.GetBallType() == currentBallType && loopBreaker > 0)
            {
                if (nextBallsToRemove.Contains(nextBallAttached))
                {
                    Debug.LogError("Please Check Code Once");
                    return;
                }
        
                nextBallsToRemove.Add(nextBallAttached);
                nextBallAttached = nextBallAttached.nextAttachedBall;
                
                if (!nextBallAttached)
                {
                    break;
                }
                
                loopBreaker--;
            }

            if (loopBreaker <= 0)
            {
                Debug.LogError("Possible Infinite Loop, Please Check Match Handler Code For Next Ball Attached");
                return;
            }
        }
        
        //We Remove Balls from Head To Tail Direction, List is Populated In That Order
        for (int i = nextBallsToRemove.Count - 1; i >= 0; i--)
        {
            if (allBallsToRemove.Contains(nextBallsToRemove[i]))
            {
                Debug.LogError("Please Check Code Once");
                return;
            }
            
            allBallsToRemove.Add(nextBallsToRemove[i]);
        }
        
        allBallsToRemove.Add(ballHit);
        
        for (int i = 0; i < prevBallsToRemove.Count; i++)
        {
            if (allBallsToRemove.Contains(prevBallsToRemove[i]))
            {
                Debug.LogError("Please Check Code Once");
                return;
            }
            
            allBallsToRemove.Add(prevBallsToRemove[i]);
        }
        
        OnMatchSuccess?.Invoke(allBallsToRemove);
    }
}