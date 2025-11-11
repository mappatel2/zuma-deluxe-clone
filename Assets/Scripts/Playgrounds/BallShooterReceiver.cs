using UnityEngine;

public class BallShooterReceiver : MonoBehaviour
{
    private string[] m_SplitSerialMsgStr;

    private int m_LeftButtonPress;
    private int m_RightButtonPress;

    private float m_AccelerationX;
    private float m_AccelerationY;
    private float m_AccelerationZ;
    private float m_TempAccelerationX;
    private float m_TempAccelerationY;
    private float m_TempAccelerationZ;

    public float accelerationX => m_AccelerationX;
    public float accelerationY => m_AccelerationY;
    public float accelerationZ => m_AccelerationZ;
    public int leftButtonPress => m_LeftButtonPress;
    public int rightButtonPress => m_RightButtonPress;

    private void OnMessageArrived(string msg)
    {
        m_SplitSerialMsgStr = msg.Split(',');
        
        if (m_SplitSerialMsgStr.Length > 0)
        {
            float.TryParse(m_SplitSerialMsgStr[0], out m_TempAccelerationX);
            if (m_TempAccelerationX != 0f)
            {
                m_AccelerationX = m_TempAccelerationX;
            }
        }

        if (m_SplitSerialMsgStr.Length > 1)
        {
            float.TryParse(m_SplitSerialMsgStr[1], out m_TempAccelerationY);
            if (m_TempAccelerationX != 0f)
            {
                m_AccelerationY = m_TempAccelerationY;
            }
        }

        if (m_SplitSerialMsgStr.Length > 2)
        {
            float.TryParse(m_SplitSerialMsgStr[2], out m_TempAccelerationZ);
            if (m_TempAccelerationX != 0f)
            {
                m_AccelerationZ = m_TempAccelerationZ;
            }
        }

        if (m_SplitSerialMsgStr.Length > 3)
        {
            int.TryParse(m_SplitSerialMsgStr[3], out m_LeftButtonPress);
        }
        
        if (m_SplitSerialMsgStr.Length > 4)
        {
            int.TryParse(m_SplitSerialMsgStr[4], out m_RightButtonPress);
        }
    }
    
    // Invoked when a connect/disconnect event occurs. The parameter 'success'
    // will be 'true' upon connection, and 'false' upon disconnection or
    // failure to connect.
    private void OnConnectionEvent(bool success)
    {
        Debug.Log($"Connection Established : {success}");
    }
}
