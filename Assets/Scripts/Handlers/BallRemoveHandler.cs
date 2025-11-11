using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BallRemoveHandler : MonoBehaviour, ISystemInitializer
{
    private BallChainHandler m_BallChainHandler;
    
    private List<Ball> m_BallsToRemove;
    private int m_CountOfBallsToRemove = -1;

    private void OnEnable()
    {
        GameManager.InitSystem += InitSystem;
        MatchHandler.OnMatchSuccess += RemoveBalls;
    }

    private void Start()
    {
        m_BallChainHandler = FindObjectOfType<BallChainHandler>();
    }

    private void OnDisable()
    {
        GameManager.InitSystem -= InitSystem;
        MatchHandler.OnMatchSuccess -= RemoveBalls;
    }

    public void InitSystem()
    {
        m_BallsToRemove = new List<Ball>();
    }

    private void RemoveBalls(List<Ball> ballsToRemoveParam)
    {
        if (ballsToRemoveParam.Count == 0)
        {
            Debug.LogError("Please Check The List Of Balls To Remove Once It is Empty");
            return;
        }

        m_BallsToRemove.Clear();
        foreach (var ballToRemove in ballsToRemoveParam)
        {
            m_BallsToRemove.Add(ballToRemove);
        }
        m_CountOfBallsToRemove = m_BallsToRemove.Count;

        for (int i = 0; i < m_BallsToRemove.Count; i++)
        {   
            StartCoroutine(RemoveBall(m_BallsToRemove[i], i * 0.05f));
        }
    }
    
    private IEnumerator RemoveBall(Ball ballToRemove, float delay)
    {
        Transform ballToRemoveTf = ballToRemove.transform;
        Tween ballScaleDownTween = ballToRemoveTf.DOScale(0f, 0.25f).SetDelay(delay).SetEase(Ease.OutQuart);
        while (ballScaleDownTween.IsActive())
        {
            yield return null;
        }
        
        OnBallRemoved();
    }

    private void OnBallRemoved()
    {
        m_CountOfBallsToRemove--;
        
        if (m_CountOfBallsToRemove <= 0)
        {
            //As Balls Are Removed In the Order Head -> Tail, First Ball That is Removed Becomes Tail Of Chain
            Ball firstBallRemoved = m_BallsToRemove[0];
            Ball lastBallRemoved = m_BallsToRemove[^1];
            m_BallChainHandler.SetupChain(firstBallRemoved, lastBallRemoved);
            
            foreach(Ball ballRemoved in m_BallsToRemove)
            {
                ballRemoved.OnBallRemoved();
            }
            
            m_BallsToRemove.Clear();
            
            Debug.Log($"All Balls Removed On Making Match");
        }
    }
}
