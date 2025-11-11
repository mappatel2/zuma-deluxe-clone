using System.Collections.Generic;
using UnityEngine;

public class ShootingBallPool : MonoBehaviour
{
    [SerializeField] private Transform shootingBallParentTf;
    [SerializeField] private GameObject shootingBallPrefab;

    private const int k_ShootingBallPoolCount = 15;
    [SerializeField] private List<ShootingBall> m_ShootingBallsList;

    public void InitPool()
    {
        m_ShootingBallsList = new List<ShootingBall>();
        for (int i = 0; i < k_ShootingBallPoolCount; i++)
        {
            SpawnShootingBall();
        }
    }

    public ShootingBall GetShootingBall()
    {
        if (m_ShootingBallsList.Count == 0)
        {
            SpawnShootingBall();
        }

        ShootingBall shootingBall = m_ShootingBallsList[0];
        m_ShootingBallsList.RemoveAt(0);
        shootingBall.gameObject.SetActive(true);
        return shootingBall;
    }

    private void SpawnShootingBall()
    {
        GameObject shootingBallGo = Instantiate(shootingBallPrefab, shootingBallParentTf);
        Transform shootingBallTf = shootingBallGo.transform;
        shootingBallTf.localPosition = Vector3.zero;
        
        ShootingBall shootingBall = shootingBallGo.GetComponent<ShootingBall>();
        shootingBall.OnBallReset += OnBallReset;
        
        m_ShootingBallsList.Add(shootingBall);
        shootingBallGo.SetActive(false);
    }

    private void OnBallReset(ShootingBall shootingBall)
    {
        shootingBall.transform.SetParent(shootingBallParentTf);
        shootingBall.transform.localPosition = Vector3.zero;
        m_ShootingBallsList.Add(shootingBall);
        shootingBall.gameObject.SetActive(false);
    }
}