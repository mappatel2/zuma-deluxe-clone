using DG.Tweening;
using UnityEngine;

public class BallShooter : MonoBehaviour, ISystemInitializer
{
    [SerializeField] private Transform primaryBallHolder;
    [SerializeField] private Transform secondaryBallHolder;
    [SerializeField] private GameObject secondaryBallDescriptor;
    [SerializeField] private BallItemData ballPrefabData;
    [SerializeField] private ShootingBallSwitcher shootingBallSwitcher;
    [SerializeField] private ShootingBallPool shootingBallPool;
    [SerializeField] private BallShooterReceiver ballShooterInputReceiver;
    [SerializeField] private BallSwitcherReceiver shootingBallSwitchReceiver;
    [SerializeField] private float shootingBallMoveDuration;
    [SerializeField] private float shootingBallMoveDistance;

    private ShootingBall m_PrimaryBall;
    private ShootingBall m_SecondaryBall;

    private Transform m_SecondaryBallTf;
    private Transform m_PrimaryBallTf;

    private Vector3 m_MousePoint;
    private Vector3 m_RotationVector;
    private Vector3 m_ShootPoint;
    private Vector3 m_ShootDirection;

    private bool m_CanShoot = false;
    private bool m_CanSwitch = false;
    private bool m_CanRotate = false;
    private bool m_IsSwitching = false;
    private bool m_MouseClickedThisFrame = false;

    private GameManager m_GameManager;
    private Quaternion m_RotationQuaternion;
    private BallType m_TempBallType;
    private Color m_TempBallColor;
    private const float k_RotateDuration = 0.25f;
    private float m_TempRotationAngle;
    private float m_CurrentRotationAngle;
    private Camera m_Camera;
    private MeshRenderer m_SecondaryBallDescriptorRenderer;
    private Color m_SecondaryBallColor;
    private readonly int m_ColorPropertyId = Shader.PropertyToID("_Color");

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
        m_Camera = Camera.main;
        m_GameManager = FindObjectOfType<GameManager>();
        m_SecondaryBallDescriptorRenderer = secondaryBallDescriptor.GetComponent<MeshRenderer>();
        
        shootingBallPool.InitPool();
        shootingBallSwitcher.InitSwitcher();
        
        UpdateBalls();
        
        Invoke(nameof(EnableSwitching), 0.3f);
        Invoke(nameof(EnableRotation), 0.3f);
    }

    private void Update()
    {
        GetPlayerInputs();
        RotateShooter();
        ShootBall();
    }

    private void GetPlayerInputs()
    {
        m_MouseClickedThisFrame = false;
        
        if (ballShooterInputReceiver.gameObject.activeSelf)
        {
            if (ballShooterInputReceiver.leftButtonPress == 1)
            {
                m_MouseClickedThisFrame = true;
            }

            if (ballShooterInputReceiver.rightButtonPress == 1)
            {
                m_MouseClickedThisFrame = true;
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                m_MouseClickedThisFrame = true;
            }
        
            m_MousePoint = m_Camera.ScreenToWorldPoint(Input.mousePosition);
        }

        if (shootingBallSwitchReceiver.gameObject.activeSelf)
        {
            if (shootingBallSwitchReceiver.leftButtonPress == 1)
            {
                SwitchBalls(false);
            }
            else if (shootingBallSwitchReceiver.rightButtonPress == 1)
            {
                SwitchBalls(true);
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                SwitchBalls(true);
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                SwitchBalls(false);
            }
        }
    }

    private void RotateShooter()
    {
        if (!m_CanRotate)
        {
            return;
        }

        if (m_GameManager.isGameEnd || m_GameManager.isEndReached)
        {
            return;
        }

        if (ballShooterInputReceiver.gameObject.activeSelf)
        {
            m_TempRotationAngle = Mathf.Atan2(-ballShooterInputReceiver.accelerationY / 10f, ballShooterInputReceiver.accelerationX / 10f) * Mathf.Rad2Deg;
            if (ballShooterInputReceiver.accelerationX >= 0f && ballShooterInputReceiver.accelerationX < 0.05f)
            {
                if (Mathf.Abs(m_CurrentRotationAngle - 90f) > 10f)
                {
                
                }
                else
                {
                    m_CurrentRotationAngle = m_TempRotationAngle;
                }
            }
            else
            {
                m_CurrentRotationAngle = m_TempRotationAngle;
            }
        }
        else
        {
            Vector3 rotationVector = (m_MousePoint - transform.position).normalized; 
            m_CurrentRotationAngle = Mathf.Atan2(rotationVector.y, rotationVector.x) * Mathf.Rad2Deg;
        }
        m_RotationQuaternion = Quaternion.AngleAxis(m_CurrentRotationAngle, Vector3.forward);
        transform.DORotateQuaternion(m_RotationQuaternion, k_RotateDuration).SetEase(Ease.OutQuad);
    }

    private void ShootBall()
    {
        if (!m_CanShoot)
        {
            return;
        }

        if (!m_MouseClickedThisFrame)
        {
            return;
        }

        if (!m_GameManager.canShoot)
        {
            return;
        }

        m_CanShoot = false;
        
        m_PrimaryBall.transform.SetParent(null);
        m_PrimaryBall.InitMovement(shootingBallMoveDuration, shootingBallMoveDistance);
        
        UpdateBalls(0.2f);
    }

    #region Balls Update Part

    private void UpdateBalls(float moveDelay = 0f)
    {
        m_CanShoot = false;
        m_CanSwitch = false;
        
        if (!m_SecondaryBall)
        {
            SpawnSecondaryBall();
        }

        m_PrimaryBall = m_SecondaryBall;
        m_PrimaryBallTf = m_PrimaryBall.transform;
        m_PrimaryBallTf.SetParent(primaryBallHolder);
        m_PrimaryBall.InitType(shootingBallSwitcher.GetCurrentBallType(), shootingBallSwitcher.GetCurrentBallColor());
        
        m_PrimaryBallTf.DOLocalMove(Vector3.zero, 0.25f).SetEase(Ease.OutQuad).SetDelay(moveDelay).OnComplete(() =>
        {
            m_CanShoot = true;
            m_CanSwitch = true;
        });
        
        SpawnSecondaryBall();
    }

    private void SpawnSecondaryBall()
    {
        GetShootingBall(out m_SecondaryBall, secondaryBallHolder);
        m_SecondaryBallTf = m_SecondaryBall.transform;
        m_SecondaryBallTf.localPosition = Vector3.zero;
    }

    private void GetShootingBall(out ShootingBall shootingBall, Transform parentTf)
    {
        m_TempBallType = ballPrefabData.GetRandomBallType();
        m_TempBallColor = ballPrefabData.GetBallColorFromType(m_TempBallType);
        shootingBall = shootingBallPool.GetShootingBall();
        shootingBall.Init();
        shootingBall.transform.SetParent(parentTf);
    }

    //We Switch Primary And Secondary Balls With Each Other
    private void SwitchBalls(bool rotateClockwise)
    {
        if (!m_CanSwitch || m_IsSwitching || !m_SecondaryBall || !m_PrimaryBall)
        {
            return;
        }
        
        m_IsSwitching = true;
        m_CanShoot = false;

        ShootingBall tempShootingBall = m_PrimaryBall;
        m_PrimaryBall = m_SecondaryBall;
        m_SecondaryBall = tempShootingBall;

        m_PrimaryBallTf = m_PrimaryBall.transform;
        m_SecondaryBallTf = m_SecondaryBall.transform;
        
        m_PrimaryBallTf.SetParent(primaryBallHolder);
        m_SecondaryBallTf.SetParent(secondaryBallHolder);

        shootingBallSwitcher.SwitchBalls(rotateClockwise, 0.25f);

        m_PrimaryBall.InitType(shootingBallSwitcher.GetCurrentBallType(), shootingBallSwitcher.GetCurrentBallColor());
        m_PrimaryBallTf.DOLocalMove(Vector3.zero, 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            m_CanShoot = true;
            m_IsSwitching = false;
        });
        
        m_SecondaryBallTf.DOLocalMove(Vector3.zero, 0.25f).SetEase(Ease.OutQuad);
    }

    #endregion

    private void DisableRotation()
    {
        m_CanRotate = false;
    }

    private void EnableRotation()
    {
        m_CanRotate = true;
    }

    private void DisableSwitching()
    {
        m_CanSwitch = false;
    }

    private void EnableSwitching()
    {
        m_CanSwitch = true;
    }

    private void DestroyBall(GameObject ballToDestroy)
    {
        Destroy(ballToDestroy);
    }
}