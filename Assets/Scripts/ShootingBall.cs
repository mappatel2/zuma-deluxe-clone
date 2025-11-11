using DG.Tweening;
using UnityEngine;

public class ShootingBall : MonoBehaviour
{
    [SerializeField] private MeshRenderer ballRenderer;

    private BallType m_BallType;
    private Color m_BallColor;

    private Vector3 m_InitialScale;
    private bool m_IsMoving = false;
    private Vector2 m_MovementVector;
    private Vector2 m_MovementDirection;
    private float m_MoveDuration;
    private float m_MoveDistance;
    
    private Collider[] m_ColliderResults;
    private float m_ColliderRadius;
    private int m_CollisionCheckCount = 2;
    private int m_ChainBallLayerIndex;
    private int m_ColliderResultPositiveCount;
    
    private static int s_ColorPropertyId = Shader.PropertyToID("_Color");
    private static string s_ChainBallLayerMask = "Chain Ball";

    public BallType ballType => m_BallType;

    public event System.Action<ShootingBall> OnBallReset;
    public static event System.Action<ShootingBallHitData> OnBallHit;   

    private void Awake()
    {
        if (!ballRenderer)
        {
            ballRenderer = GetComponent<MeshRenderer>();
            ballRenderer.enabled = false;
        }
    }

    private void Start()
    {
        m_InitialScale = transform.localScale;
    }

    private void FixedUpdate()
    {
        if (!m_IsMoving)
        {
            return;
        }

        Physics.OverlapSphereNonAlloc(transform.position, m_ColliderRadius, m_ColliderResults, 1 << m_ChainBallLayerIndex);
        if (m_ColliderResults.Length != 0)
        {
            foreach(Collider colliderResult in m_ColliderResults)
            {
                if (colliderResult)
                {
                    m_ColliderResultPositiveCount++;
                }
            }

            if (m_ColliderResultPositiveCount > 0)
            {
                m_CollisionCheckCount--;
                if (m_CollisionCheckCount <= 0)
                {
                    OnHit(m_ColliderResults, transform.position);

                    for (int i = 0; i < m_ColliderResults.Length; i++)
                    {
                        m_ColliderResults[i] = null;
                    }
                    
                    ResetBall();
                }
            }

            m_ColliderResultPositiveCount = 0;
        }
    }

    public void Init()
    {
        m_ColliderResults = new Collider[2];
        m_ChainBallLayerIndex = LayerMask.NameToLayer(s_ChainBallLayerMask);
        m_ColliderRadius = GetComponent<SphereCollider>().radius;
        ballRenderer.enabled = false;
    }

    public void InitType(BallType ballTypeParam, Color ballColor)
    {
        m_BallType = ballTypeParam;
        m_BallColor = ballColor;
        ballRenderer.material.SetColor(s_ColorPropertyId, m_BallColor);
        ballRenderer.enabled = true;
    }

    public void InitMovement(float moveDuration, float moveDistance)
    {
        m_MovementDirection = transform.position;
        m_MovementDirection.Normalize();
        m_MoveDuration = moveDuration;
        m_MoveDistance = moveDistance;
        MoveBall();
    }

    private void MoveBall()
    {
        m_IsMoving = true;
        transform.DOMove(m_MovementDirection * m_MoveDistance, m_MoveDuration).OnComplete(() =>
        {
            ResetBall();
        });
    }

    private void ResetBall(bool scaleDown = false)
    {
        m_IsMoving = false;
        transform.DOKill();
        m_BallType = BallType.None;

        m_ColliderResultPositiveCount = 0;
        m_CollisionCheckCount = 2;
        
        if (scaleDown)
        {
            transform.DOScale(0f, 0.25f).OnComplete(() =>
            {
                ballRenderer.enabled = false;
                transform.localScale = m_InitialScale;
                OnBallReset?.Invoke(this);
            });
            return;
        }
        
        OnBallReset?.Invoke(this);
    }

    private void OnHit(Collider[] colliderResults, Vector2 shootingBallPositionParam)
    {
        Ball firstBall = null, secondBall = null;

        if (colliderResults[0])
        {
            firstBall = colliderResults[0].GetComponent<Ball>();
        }

        if (colliderResults[1])
        {
            secondBall = colliderResults[1].GetComponent<Ball>();
        }

        ShootingBallHitData shootingBallHitData = new ShootingBallHitData()
        {
            firstBallHit = firstBall,
            secondBallHit = secondBall,
            ballType = m_BallType,
            shootingBallPosition = shootingBallPositionParam
        };
        
        OnBallHit?.Invoke(shootingBallHitData);
    }
}

public struct ShootingBallHitData
{
    public Ball firstBallHit;
    public Ball secondBallHit;
    public BallType ballType;
    public Vector2 shootingBallPosition;
}
