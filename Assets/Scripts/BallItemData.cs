using System.Collections.Generic;
using UnityEngine;

public enum BallType
{
    Red = 0,
    Blue = 1,
    Green = 2,
    Yellow = 3,
    None = 4
}

[CreateAssetMenu(menuName = "ScriptableObjects/Ball Prefabs", fileName = "Ball Prefab Data")]
public class BallItemData : ScriptableObject
{
    [System.Serializable]
    private struct BallData
    {
        public BallType type;
        public Color colorDescriptor;
    }
    
    [SerializeField] private BallData[] ballDataArr;

    private Dictionary<BallType, Color> m_BallTypeColorDict;

    private void Init()
    {
        if (ballDataArr == null)
        {
            Debug.LogError("Ball Prefabs Array is Null, Please Check Once");
            return;
        }

        if (ballDataArr.Length == 0)
        {
            Debug.LogError("Ball Prefabs Array Is Empty, Please Check Once");
        }

        if (m_BallTypeColorDict != null) 
        {
            if (m_BallTypeColorDict.Count != 0)
            {
                return;
            }
        }
        
        m_BallTypeColorDict = new Dictionary<BallType, Color>();
        if (ballDataArr.Length == 0)
        {
            return;
        }

        foreach (BallData ballData in ballDataArr)
        {
            if (!m_BallTypeColorDict.ContainsKey(ballData.type))
            {
                m_BallTypeColorDict.Add(ballData.type, ballData.colorDescriptor);
            }
        }
    }

    public void GetBallTypes(out List<BallType> allBallTypes)
    {
        allBallTypes = new List<BallType>();
        foreach (var ballData in ballDataArr)
        {
            if (!allBallTypes.Contains(ballData.type))
            {
                allBallTypes.Add(ballData.type);
            }
        }
    }

    public BallType GetRandomBallType()
    {
        if (ballDataArr == null)
        {
            return BallType.None;
        }

        if (ballDataArr.Length == 0)
        {
            return BallType.None;
        }
        
        int ballIndex = Random.Range(0, ballDataArr.Length);
        return ballDataArr[ballIndex].type;
    }

    public Color GetBallColorFromType(BallType ballType)
    {
        Init();
        
        if (!m_BallTypeColorDict.ContainsKey(ballType))
        {
            Debug.LogError("Some Issue With Ball Type and Color Descriptor");
            return Color.magenta;
        }

        return m_BallTypeColorDict[ballType];
    }
}