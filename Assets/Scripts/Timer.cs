using System;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private float totalTime;
    [SerializeField] private Slider timeSlider;

    private float m_CurrentTimerValue;
    private bool m_UpdateTimer;
    private float m_TimeElapsed;

    public static event Action OnTimerStart;
    public static event Action OnTimerEnd;

    private void OnEnable()
    {
        GameManager.InitSystem += InitTimer;
    }

    private void OnDisable()
    {
        GameManager.InitSystem -= InitTimer;
    }

    private void InitTimer()
    {
        m_CurrentTimerValue = 0;
        
        timeSlider.minValue = 0;
        timeSlider.maxValue = totalTime;
        timeSlider.value = 0;

        m_UpdateTimer = true;
        
        OnTimerStart?.Invoke();
    }

    private void Update()
    {
        if (!m_UpdateTimer)
        {
            return;
        }

        while (m_TimeElapsed <= totalTime)
        {
            m_CurrentTimerValue = Mathf.Lerp(0f, totalTime, m_TimeElapsed / totalTime);
            timeSlider.value = m_CurrentTimerValue;
            m_TimeElapsed += Time.deltaTime;
            return;
        }

        OnTimeEnded();
    }

    private void OnTimeEnded()
    {
        m_UpdateTimer = false;
        OnTimerEnd?.Invoke();
    }
}
