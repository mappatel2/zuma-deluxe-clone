using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ShootingBallSwitcher : MonoBehaviour
{
    private struct BallTypeHolder
    {
        public BallType ballType;
        public Color ballColor;
        public string ballColorNameInitial;
        public MeshRenderer ballTypeHolderRenderer;

        public void SetColor()
        {
            string ballColorName = ballType.ToString().ToLowerInvariant();
            ballColorNameInitial = ballColorName[0].ToString();
            ballTypeHolderRenderer.material.SetColor("_Color", ballColor);
        }
    }

    [SerializeField] private BallItemData ballItemData;
    [SerializeField] private Transform ballTypeHolderPivot;
    [SerializeField] private Transform[] ballTypeHolderTransformArr;
    
    private BallTypeHolder[] m_BallTypeHolders;
    private BallTypeHolder m_CurrentBallTypeHolder;
    private int m_TempBallTypeHolderIndex;
    private int m_CurrentBallTypeHolderIndex;
    private Vector3 m_CurrentPivotRotation;
    private bool m_IsInitialized;

    public void InitSwitcher()
    {
        if (m_IsInitialized)
        {
            return;
        }

        ballItemData.GetBallTypes(out List<BallType> allBallTypes);
        if (allBallTypes.Count != ballTypeHolderTransformArr.Length)
        {
            Debug.LogError("Ball Type Holder Count Is Not Equal To Ball Types Available");
            return;
        }

        m_BallTypeHolders = new BallTypeHolder[4];

        for (int i = 0; i < ballTypeHolderTransformArr.Length; i++)
        {
            int randomBallTypeIndex = Random.Range(0, allBallTypes.Count);
            BallType randomBallType = allBallTypes[randomBallTypeIndex];
            allBallTypes.Remove(randomBallType);

            m_BallTypeHolders[i] = new BallTypeHolder()
            {
                ballType = randomBallType,
                ballColor = ballItemData.GetBallColorFromType(randomBallType),
                ballTypeHolderRenderer = ballTypeHolderTransformArr[i].GetComponent<MeshRenderer>()
            };
            
            m_BallTypeHolders[i].SetColor();
        }

        SetCurrentBallTypeHolder(0);
        m_CurrentPivotRotation = ballTypeHolderPivot.localEulerAngles;
        m_IsInitialized = true;
    }

    public void SwitchBalls(bool rotateClockwise, float rotateDuration)
    {
        if (!rotateClockwise)
        {
            m_CurrentPivotRotation.z += 90f;
        }
        else
        {
            m_CurrentPivotRotation.z -= 90f;
        }
        
        UpdateCurrentBallTypeHolderIndex(rotateClockwise);
        ballTypeHolderPivot.DOLocalRotate(m_CurrentPivotRotation, rotateDuration).SetEase(Ease.InQuad);
    }

    private void UpdateCurrentBallTypeHolderIndex(bool rotateClockwise)
    {
        if (!rotateClockwise)
        {
            m_TempBallTypeHolderIndex++;
            if (m_TempBallTypeHolderIndex >= m_BallTypeHolders.Length)
            {
                m_TempBallTypeHolderIndex = 0;
            }
        }
        else
        {
            m_TempBallTypeHolderIndex--;
            if (m_TempBallTypeHolderIndex < 0)
            {
                m_TempBallTypeHolderIndex = m_BallTypeHolders.Length - 1;
            }
        }
        
        SetCurrentBallTypeHolder(m_TempBallTypeHolderIndex);
    }

    private void SetCurrentBallTypeHolder(int ballTypeHolderIndex)
    {
        m_CurrentBallTypeHolderIndex = ballTypeHolderIndex;
        m_CurrentBallTypeHolder = m_BallTypeHolders[m_CurrentBallTypeHolderIndex];
    }

    public BallType GetCurrentBallType()
    {
        return m_CurrentBallTypeHolder.ballType;
    }

    public Color GetCurrentBallColor()
    {
        return m_CurrentBallTypeHolder.ballColor;
    }

    public string GetCurrentBallColorNameInitial()
    {
        return m_CurrentBallTypeHolder.ballColorNameInitial;
    }
}