using System.Collections;
using UnityEngine;

public class BallSwitcherReceiver : MonoBehaviour
{
    [SerializeField] private SerialController serialController;
    [SerializeField] private ShootingBallSwitcher shootingBallSwitcher;
    
    private string[] m_SplitSerialMsgStr;

    private int m_LeftButtonPress;
    private int m_RightButtonPress;

    public int leftButtonPress => m_LeftButtonPress;
    public int rightButtonPress => m_RightButtonPress;

    private void WriteMessage()
    {
        // Debug.Log(shootingBallSwitcher.GetCurrentBallColorNameInitial());
        serialController.SendSerialMessage(shootingBallSwitcher.GetCurrentBallColorNameInitial());
    }

    private void OnMessageArrived(string msg)
    {
        m_SplitSerialMsgStr = msg.Split(',');
        
        if (m_SplitSerialMsgStr.Length > 1)
        {
            int.TryParse(m_SplitSerialMsgStr[0], out m_LeftButtonPress);
            int.TryParse(m_SplitSerialMsgStr[1], out m_RightButtonPress);
        }
        else if (m_SplitSerialMsgStr.Length > 0)
        {
            int.TryParse(m_SplitSerialMsgStr[0], out m_LeftButtonPress);
        }
    }
    
    // Invoked when a connect/disconnect event occurs. The parameter 'success'
    // will be 'true' upon connection, and 'false' upon disconnection or
    // failure to connect.
    private void OnConnectionEvent(bool success)
    {
        Debug.Log($"Connection Established : {success}");

        if (success)
        {
            StartCoroutine(SendMessage());
        }
    }

    private IEnumerator SendMessage()
    {
        while (true)
        {
            WriteMessage();
            // yield break;
            yield return new WaitForSecondsRealtime(1.25f);
        }
    }
}
