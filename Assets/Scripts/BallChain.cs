using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BallChain
{
    public Ball tailBall { get; private set; }
    public Ball headBall { get; private set; }
    public List<Ball> ballsInChain { get; private set; }
    public bool isMovingBack { get; private set; }

    private BallChainHandler m_BallChainHandler;

    public BallChain(BallChainHandler ballChainHandler)
    {
        ballsInChain = new List<Ball>();
        m_BallChainHandler = ballChainHandler;
    }
    
    public void AddBallsToChain(Ball ballAtTail)
    {
        tailBall = ballAtTail;
        
        Ball currentBall = tailBall;

        int loopBreaker = 3000;
        while (currentBall && loopBreaker > 0)
        {
            if (ballsInChain.Contains(currentBall))
            {
                Debug.LogError($"Please Check The Ball Being Added To The Chain, Since It has Already Been Added : {currentBall.name}");
                return;
            }

            //This Means That Balls Is Part of Some Other Chain, Hence Will Have To Stop Adding Balls Here
            if (currentBall.IsPartOfBallChain())
            {
                break;
            }
            
            ballsInChain.Add(currentBall);
            currentBall.ballChain = this;
            
            currentBall = currentBall.nextAttachedBall;
            loopBreaker--;
        }

        if (loopBreaker <= 0)
        {
            Debug.LogError("Possible Infinite While Loop While Adding Balls To Chain");
            return;
        }
        
        headBall = ballsInChain[^1];
        
        Debug.Log("All Balls Added in Chain");
    }

    public IEnumerator MoveBallsToConnectToHead(System.Action<BallChain, bool> onChainGettingConnected)
    {
        float distanceTravelledByTailBall = tailBall.GetDistanceTravelled();
        float distanceTravelledByHeadBall = tailBall.prevAttachedBall.GetDistanceTravelled();
        int loopBreaker = 3000;
        isMovingBack = true;
        
        while (Mathf.Abs(distanceTravelledByTailBall - distanceTravelledByHeadBall) > 1f && loopBreaker > 0)
        {
            //If Tail Ball Gets Destroyed
            if (!tailBall)
            {
                yield break;
            }
            
            //We Move Back Only When Ball Type of Tail Ball is Similar to Previous Ball
            //If that is Not True we Break
            if (tailBall.GetBallType() != tailBall.prevAttachedBall.GetBallType())
            {
                isMovingBack = false;
                onChainGettingConnected?.Invoke(this, false);
                yield break;
            }
            
            foreach (Ball ballInChain in ballsInChain)
            {
                ballInChain.MoveBy(-(Time.deltaTime * 10f));
            }
            
            distanceTravelledByTailBall = tailBall.GetDistanceTravelled();
            
            yield return null;
            
            loopBreaker--;
        }
        
        isMovingBack = false;

        if (loopBreaker <= 0)
        {
            Debug.LogError($"Potential While Loop When Moving Balls Back To Getting Connected");
            yield break;
        }
        
        Debug.Log("Balls Moving Back Complete");
        // DestroyChain();
        onChainGettingConnected?.Invoke(this, true);
    }

    public IEnumerator WaitForTailToGetConnected(System.Action<BallChain, bool> onChainMove)
    {
        float distanceTravelledByTailBall = tailBall.GetDistanceTravelled();
        float distanceTravelledByHeadBall = tailBall.prevAttachedBall.GetDistanceTravelled();

        while (Mathf.Abs(distanceTravelledByTailBall - distanceTravelledByHeadBall) > 1f)
        {
            //If By Any chance Tail Ball Is Remove Then We Stop The Coroutine
            if (!tailBall)
            {
                yield break;
            }
            
            //If There is No Ball Before This One Then We Have to Move the Chain
            if (!tailBall.prevAttachedBall)
            {
                onChainMove?.Invoke(this, true);
                yield break;
            }
            
            //Ball Chain Waits When Tail Ball Type is Different from Previous Attached Ball
            //We End Coroutine if it is not true
            if (tailBall.GetBallType() == tailBall.prevAttachedBall.GetBallType())
            {
                onChainMove?.Invoke(this, false);
                yield break;
            }
            
            distanceTravelledByHeadBall = tailBall.prevAttachedBall.GetDistanceTravelled();
            distanceTravelledByTailBall = tailBall.GetDistanceTravelled();
            yield return null;
        }

        Debug.Log("Balls Waiting Complete");
        //DestroyChain();
        onChainMove?.Invoke(this, true);
    }

    public void DestroyChain()
    {
        foreach (Ball ball in ballsInChain)
        {
            ball.ballChain = null;
        }
        ballsInChain = null;
    }

    //Add The Ball To Existing Ball Chain
    //We Check If This Ball Could be A Head Ball or Tail Ball
    public void AddBallToChain(Ball ballToAdd)
    {
        if (ballToAdd.prevAttachedBall == headBall)
        {
            headBall = ballToAdd;
        }

        if (ballToAdd.nextAttachedBall == tailBall)
        {
            tailBall = ballToAdd;
        }

        if (ballsInChain.Contains(ballToAdd))
        {
            Debug.LogError($"Cannot Add The Ball {ballToAdd.name} -> {ballToAdd.GetDistanceTravelled()} Since It is Already in the Chain");
            return;
        }
        
        ballsInChain.Add(ballToAdd);
        ballToAdd.ballChain = this;
    }

    //We Return The Boolean To Send Back If A New Ball Chain Can Be Formed Once This One Breaks Up
    public bool UpdateChainOnRemovingBalls(Ball firstBallRemoved, Ball lastBallRemoved)
    {
        //If Entire Chain is Destroyed
        if (firstBallRemoved == headBall && lastBallRemoved == tailBall)
        {
            headBall = null;
            tailBall = null;
            return false;
        }
        
        //We Are Destroying Bottom End Of The Chain, Hence There is No Need Of Generating New Chain
        //We Just Update the Tail Ball
        if (lastBallRemoved == tailBall)
        {
            tailBall = firstBallRemoved.nextAttachedBall;
            if (tailBall.ballChain != this)
            {
                Debug.LogError("You Have Added Tail Ball Of Some Other Chain To This Particular Chain");
                return false;
            }

            return false;
        }

        //We Are Destroying Top End Of The Chain, Hence There is No Need Of Generating New Chain
        //We Just Update the Head Ball
        if (firstBallRemoved == headBall)
        {
            headBall = lastBallRemoved.prevAttachedBall;
            if (tailBall.ballChain != this)
            {
                Debug.LogError("You Have Added Tail Ball Of Some Other Chain To This Particular Chain");
                return false;
            }
            return false;
        }
        
        //Scenario Wherein Both the Removed Balls Exist In The Middle
        //In This Case We Update The Head Ball Of Current Chain And
        //Generate A New Chain

        Ball ballToRemove = firstBallRemoved.nextAttachedBall;

        int loopBreaker = 3000;
        while (ballToRemove != headBall && loopBreaker > 0)
        {
            ballToRemove.RemoveBallFromChain();
            ballToRemove = ballToRemove.nextAttachedBall;
            loopBreaker--;
        }
        ballToRemove.RemoveBallFromChain();

        if (loopBreaker == 0)
        {
            Debug.LogError("Potential Infinite While Loop");
        }
        
        headBall = lastBallRemoved.prevAttachedBall;
        return true;
    }

    public void RemoveBallFromChain(Ball ballToRemove)
    {
        if (!ballsInChain.Contains(ballToRemove))
        {
            Debug.LogError("The Ball You Are Trying To Remove From the Chain Does not seem to exist");
            return;
        }
        
        ballsInChain.Remove(ballToRemove);
        if (ballsInChain.Count == 0)
        {
            headBall = null;
            tailBall = null;
            ballsInChain = null;
            m_BallChainHandler.RemoveChainFromList(this);
        }
    }
}