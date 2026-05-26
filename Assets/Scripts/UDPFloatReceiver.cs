using UnityEngine;
using System.Net;
using System.Net.Sockets;

public class UDPFloatReceiver : MonoBehaviour
{
    public Transform joint1;
    public Transform joint2;
    public Transform joint3;

    Quaternion joint1Start;
    Quaternion joint2Start;
    Quaternion joint3Start;

    UdpClient udp;
    int port = 5005;

    float theta1;
    float theta2;
    float theta3;

    void Start()
    {
        Application.runInBackground = true;
        joint1Start = joint1.localRotation;
        joint2Start = joint2.localRotation;
        joint3Start = joint3.localRotation;

        udp = new UdpClient(port);
        udp.BeginReceive(ReceiveCallback, null);
    }

    void ReceiveCallback(System.IAsyncResult ar)
    {
        IPEndPoint ep = new IPEndPoint(IPAddress.Any, port);

        byte[] data = udp.EndReceive(ar, ref ep);

        if (data.Length >= 12)
        {
            theta1 = System.BitConverter.ToSingle(data, 0);
            theta2 = System.BitConverter.ToSingle(data, 4);
            theta3 = System.BitConverter.ToSingle(data, 8);

            Debug.Log($"RX: {theta1}, {theta2}, {theta3}");
        }

        udp.BeginReceive(ReceiveCallback, null);
    }

    void Update()
    {
        joint1.localRotation =
            joint1Start *
            Quaternion.Euler(0, 0, theta1);

        joint2.localRotation =
            joint2Start *
            Quaternion.Euler(0, 0, theta2);

        joint3.localRotation =
            joint3Start *
            Quaternion.Euler(0, 0, theta3);
    }

    void OnApplicationQuit()
    {
        udp.Close();
    }
}