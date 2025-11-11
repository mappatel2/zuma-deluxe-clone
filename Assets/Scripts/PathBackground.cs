using System.Collections.Generic;
using PathCreation;
using UnityEngine;

public class PathBackground : MonoBehaviour, ISystemInitializer
{
    private LineRenderer m_LineRenderer;
    private GameManager m_GameManager;

    private void OnEnable()
    {
        GameManager.InitSystem += InitSystem;
    }

    private void OnDisable()
    {
        GameManager.InitSystem -= InitSystem;
    }

    public void InitSystem()
    {
        m_GameManager = FindObjectOfType<GameManager>();
        m_LineRenderer = GetComponent<LineRenderer>();
        
        VertexPath currentPath = m_GameManager.GetCurrentPath();
        float stepDistance = 0.1f;
        float currentDistance = 0f;
        List<Vector3> linePointsList = new List<Vector3>();

        while (currentDistance <= currentPath.length)
        {
            if (currentDistance > currentPath.length)
            {
                currentDistance = currentPath.length;
            }

            Vector3 currentPointPosition = currentPath.GetPointAtDistance(currentDistance, EndOfPathInstruction.Stop);
            currentPointPosition.z = 2f;
            linePointsList.Add(currentPointPosition);
            currentDistance += stepDistance;
        }

        m_LineRenderer.positionCount = linePointsList.Count;
        
        Vector3[] linePointsArr = new Vector3[linePointsList.Count];
        for (int i = 0; i < linePointsList.Count; i++)
        {
            linePointsArr[i] = linePointsList[i];
        }

        m_LineRenderer.SetPositions(linePointsArr);
    }
}
