using DG.Tweening;
using PathCreation;
using UnityEngine;

public class DeathZone : MonoBehaviour, ISystemInitializer
{
    [SerializeField] private Transform endZoneTf;

    private Vector3 m_InitialScale;
    private GameManager m_GameManager;

    private void Awake()
    {
        m_InitialScale = endZoneTf.localScale;
        endZoneTf.localScale = Vector3.zero;
    }

    private void OnEnable()
    {
        GameManager.InitSystem += InitSystem;
    }

    private void OnDisable()
    {
        GameManager.InitSystem += InitSystem;
    }

    public void InitSystem()
    {
        m_GameManager = FindObjectOfType<GameManager>();
        VertexPath currentPath = m_GameManager.GetCurrentPath();
        Debug.Log(currentPath.length);
        Vector2 endZonePosition = currentPath.GetPointAtDistance(currentPath.length, EndOfPathInstruction.Stop);
        endZoneTf.position = endZonePosition;
        endZoneTf.DOScale(m_InitialScale, 0.5f).SetEase(Ease.OutBack).SetDelay(0.2f);
    }
}
