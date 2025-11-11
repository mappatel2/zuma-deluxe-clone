using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreenUI : MonoBehaviour
{
    [SerializeField] private GameObject loseScreenUI;
    [SerializeField] private GameObject victoryScreenUI;

    private void Awake()
    {
        loseScreenUI.SetActive(false);
        victoryScreenUI.SetActive(false);
    }
    
    private void OnEnable()
    {
        GameManager.OnGameEnd += OnGameEnd;
    }

    private void OnDisable()
    {
        GameManager.OnGameEnd -= OnGameEnd;
    }

    private void OnGameEnd(bool isVictory)
    {
        if (isVictory)
        {
            victoryScreenUI.SetActive(true);
            return;
        }
        
        loseScreenUI.SetActive(true);
    }

    public void OnClickRestartLevel()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnClickNextLevel()
    {
        SceneManager.LoadScene("Game");
    }
}