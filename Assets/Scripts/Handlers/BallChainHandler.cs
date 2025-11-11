using System.Collections.Generic;
using UnityEngine;

public class BallChainHandler : MonoBehaviour, ISystemInitializer
{
    [SerializeField] private List<BallChain> m_BallChainsList;
    
    private GameManager m_GameManager;
    private MatchHandler m_MatchHandler;

    private void OnEnable()
    {
        GameManager.InitSystem += InitSystem;
    }

    private void Start()
    {
        m_GameManager = FindObjectOfType<GameManager>();
        m_MatchHandler = FindObjectOfType<MatchHandler>();
    }

    private void OnDisable()
    {
        GameManager.InitSystem -= InitSystem;
    }

    public void InitSystem()
    {
        m_BallChainsList = new List<BallChain>();
    }

    public void SetupChain(Ball firstBallRemoved, Ball lastBallRemoved)
    {
        //We Check If A Chain Could Be Formed
        if (!CanFormNewChain(firstBallRemoved, lastBallRemoved))
        {
            if (firstBallRemoved.nextAttachedBall)
            {
                firstBallRemoved.nextAttachedBall.prevAttachedBall = lastBallRemoved.prevAttachedBall;
            }

            if (lastBallRemoved.prevAttachedBall)
            {
                lastBallRemoved.prevAttachedBall.nextAttachedBall = firstBallRemoved.nextAttachedBall;
            }
            //Last Ball Removed Is Final Ball In chain
            else
            {
                //If Ball Next To First Ball Removed is Part of Chain
                //We Destroy The Chain Since It Is Base Chain Now
                if (firstBallRemoved.nextAttachedBall)
                {
                    if (firstBallRemoved.nextAttachedBall.IsPartOfBallChain())
                    {
                        firstBallRemoved.nextAttachedBall.ballChain.DestroyChain();
                    }
                }
            }
            
            m_GameManager.OnBallRemoveComplete();
            // Debug.Break();
            return;
        }
        
        Ball ballAtTailOfChain = firstBallRemoved.nextAttachedBall;
        ballAtTailOfChain.prevAttachedBall = lastBallRemoved.prevAttachedBall;
        lastBallRemoved.prevAttachedBall.nextAttachedBall = ballAtTailOfChain;

        BallChain ballChain = new BallChain(this);
        ballChain.AddBallsToChain(ballAtTailOfChain);
            
        m_BallChainsList.Add(ballChain);

        if (ballAtTailOfChain.GetBallType() == ballAtTailOfChain.prevAttachedBall.GetBallType())
        {
            StartCoroutine(ballChain.MoveBallsToConnectToHead(OnChainReconnectedWithHead));
            //Debug.Break();
            return;
        }
            
        Debug.Log("Chain Does Not Make A Match, Hence Will Stay There");
        StartCoroutine(ballChain.WaitForTailToGetConnected(OnChainWaitingForHeadBall));
        
        // Debug.Break();
        m_GameManager.OnBallRemoveComplete();
    }

    private void OnChainReconnectedWithHead(BallChain ballChainMovingBack, bool didChainReconnect)
    {
        //This Means Chain Reconnected and we will either have to merge the chain or destroy it
        if (didChainReconnect)
        {
            MergeChain(ballChainMovingBack, true);
        }
        //This means it did not reconnect and hence we will start Wait coroutine
        else
        {
            StartCoroutine(ballChainMovingBack.WaitForTailToGetConnected(OnChainWaitingForHeadBall));
        }
    }

    private void OnChainWaitingForHeadBall(BallChain chainThatWasWaiting, bool isWaitComplete)
    {
        //This Means Chain That Was Waiting For Head Ball To Attach To It, Since Tail Ball and 
        //Head Ball of Previous Chain Were Not The Same Type
        //If Wait is Complete, We Merge This Chain With Previous Chain
        if (isWaitComplete)
        {
            MergeChain(chainThatWasWaiting, false);
        }
        //Wait is Not Complete Means Tail Ball's Type is Now Similar to Previous Ball's Type
        //So We will have to move the chain back to connect to previous ball
        else
        {
            m_GameManager.EnableBallMovement(false);
            StartCoroutine(chainThatWasWaiting.MoveBallsToConnectToHead(OnChainReconnectedWithHead));
        }
    }

    public void RemoveChainFromList(BallChain ballChainToRemove)
    {
        if (!m_BallChainsList.Contains(ballChainToRemove))
        {
            Debug.LogError("Ball Chain You Are Trying To Remove is Not Preset in the Chains List");
            return;
        }

        m_BallChainsList.Remove(ballChainToRemove);
    }

    private bool CanFormNewChain(Ball firstBallRemoved, Ball lastBallRemoved)
    {
        //If Last Ball Remove is Not A Part of Chain, Which Means There is No Chain to Update
        if (!lastBallRemoved.IsPartOfBallChain() && !firstBallRemoved.IsPartOfBallChain())
        {
            //No Next Ball Present, Hence Cannot Form Chain            
            if (!firstBallRemoved.nextAttachedBall)
            {
                return false;
            }

            //Next Ball of First Ball That Was Removed Is Part Of Chain
            if (firstBallRemoved.nextAttachedBall.IsPartOfBallChain())
            {
                return false;
            }

            //Last Ball Removed Was the Final Ball in The chain
            if (!lastBallRemoved.prevAttachedBall)
            {
                return false;
            }
            
            return true;
        }

        if (lastBallRemoved.IsPartOfBallChain() && firstBallRemoved.IsPartOfBallChain())
        {
            //Both Balls Are Removed From the Same Chain
            if (lastBallRemoved.ballChain == firstBallRemoved.ballChain)
            {
                bool canFormChain = lastBallRemoved.ballChain.UpdateChainOnRemovingBalls(firstBallRemoved, lastBallRemoved);
                return canFormChain;
            }            
        }

        return false;
    }

    //We Return Chain That is Merged or Original Chain if Merge is Not Successful
    private void MergeChain(BallChain chainToMerge, bool checkForMatch)
    {
        Ball tailBall = chainToMerge.tailBall;

        //If There Is No Previous Ball To Tail Ball Then We Destroy The Chain
        //This can Happen When One Of Coroutines Was Stopped Because Of Previous Ball Not Being There
        if (!tailBall.prevAttachedBall)
        {
            chainToMerge.DestroyChain();
            return;
        }
        
        //Previous Ball is Part of Chain
        if (tailBall.prevAttachedBall.IsPartOfBallChain())
        {
            BallChain ballChain = tailBall.prevAttachedBall.ballChain;

            int ballCountToAdd = chainToMerge.ballsInChain.Count;
            Ball headBall = chainToMerge.headBall;
            
            chainToMerge.DestroyChain();
            m_BallChainsList.Remove(chainToMerge);
            
            Ball ballToAdd = tailBall;
            int ballsAdded = 0;
            while (ballsAdded < ballCountToAdd)
            {
                ballChain.AddBallToChain(ballToAdd);
                ballsAdded++;
                if (ballToAdd == headBall)
                {
                    break;
                }
                ballToAdd = ballToAdd.nextAttachedBall;
            }
        }
        //If Previous Ball Is Not A Part Of Chain 
        //That Means That is Original Chain and We Have to Destroy This Chain
        else
        {
            chainToMerge.DestroyChain();
            m_BallChainsList.Remove(chainToMerge);
        }
        
        if (checkForMatch)
        {
            if (!m_MatchHandler.CheckForMatch(tailBall))
            {
                m_GameManager.OnBallRemoveComplete();
            }
        }
        
        // return chainToMerge;
    }
}
