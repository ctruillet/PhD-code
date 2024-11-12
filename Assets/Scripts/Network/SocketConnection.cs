using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using System.Globalization;
using TMPro;

#if !UNITY_EDITOR
using System.Threading.Tasks;
#endif

public class SocketConnection{
    // public GameObject OptitrackAnchor;
    // public GameObject cube;
    // public GameObject smartphone;
    // public GameObject debug_text;
    // public GameObject SocketText;
    // public GameObject OptitrackScript;

    
#if !UNITY_EDITOR
    private bool _useUWP = true;
    private Windows.Networking.Sockets.StreamSocket socket;
    private Task exchangeTask, connectionTask;
#endif

#if UNITY_EDITOR
    private bool _useUWP = false;
    System.Net.Sockets.TcpClient client;
    System.Net.Sockets.NetworkStream stream;
    private Thread exchangeThread, connectionThread;
#endif

    public GameObject MyPointer;
    private Byte[] bytes = new Byte[256];
    private StreamWriter writer;
    private BinaryWriter FileWriter;
    private StreamReader reader;
    private ConcurrentQueue<string> queue = new ConcurrentQueue<string>();
    private int id = 0;

    public string _host = "192.168.1.44";
    public string _port = "53000";

    private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static long GetCurrentUnixTimestampMillis(){
        DateTime localDateTime, univDateTime;
        localDateTime = DateTime.Now;
        univDateTime = localDateTime.ToUniversalTime();
        return (long)(univDateTime - UnixEpoch).TotalMilliseconds;
    }

    public SocketConnection(){
    }

    public void Init(){
        CreateClientThread();
    }

    /*void Start()
    {
        CreateClientThread();
    }*/

    public void CreateClientThread(){
#if UNITY_EDITOR
        if (connectionThread != null) StopExchange();
        connectionThread = new System.Threading.Thread(Connect);
        connectionThread.Start();
#else
        if (connectionTask != null) StopExchange();
        connectionTask = Task.Run(() => Connect());
#endif
    }

    public void Connect(){
        if (_useUWP){
            ConnectUWP(_host, _port);
        }else{
            ConnectUnity(_host, _port);
        }
    }


#if UNITY_EDITOR
    private void ConnectUWP(string host, string port){
#else
    private async void ConnectUWP(string host, string port){
#endif
    
#if UNITY_EDITOR
        errorStatus = "UWP TCP client used in Unity!";
#else
        try{
            if (exchangeTask != null) StopExchange();

            socket = new Windows.Networking.Sockets.StreamSocket();
            Windows.Networking.HostName serverHost = new Windows.Networking.HostName(host);

            await socket.ConnectAsync(serverHost, port);

            Stream streamOut = socket.OutputStream.AsStreamForWrite();
            writer = new StreamWriter(streamOut);

            Stream streamIn = socket.InputStream.AsStreamForRead();
            reader = new StreamReader(streamIn);

            StartExchange();
        }catch (Exception e){
            Debug.LogError(e.Message);
        }
#endif
    }


    private void ConnectUnity(string host, string port){
#if !UNITY_EDITOR
        errorStatus = "Unity TCP client used in UWP!";
#else
        try{
            if (exchangeThread != null) StopExchange();

            client = new System.Net.Sockets.TcpClient(host, Int32.Parse(port));
            stream = client.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };
            FileWriter = new BinaryWriter(stream);
            StartExchange();
        }catch (Exception e){
            errorStatus = e.ToString();
            Debug.LogError(e.Message);
        }
#endif
    }

    private bool exchanging = false;
    private bool exchangeStopRequested = false;
    private string lastPacket = null;

    private string errorStatus = null;
    private string warningStatus = null;
    private string successStatus = null;
    private string unknownStatus = null;

    public void StartExchange(){
#if UNITY_EDITOR
        if (exchangeThread != null) StopExchange();

        exchangeStopRequested = false;
        exchangeThread = new System.Threading.Thread(ReceivePackets);
        exchangeThread.Start();
#else
        if (exchangeTask != null) StopExchange();

        exchangeStopRequested = false;
        exchangeTask = Task.Run(() => ReceivePackets());
#endif

    }
#if UNITY_EDITOR
    private void ReceivePackets(){
#else
    public void ReceivePackets(){
#endif
        // long start_calculus_time = GetCurrentUnixTimestampMillis();
        // long current_calculus_time = 0;
        // int msg_per_sec = 0;
        // int num_received = 0;
        while (!exchangeStopRequested){
            if (reader == null) continue;
            exchanging = true;

            string received = null;

            try{
#if UNITY_EDITOR
                byte[] bytes = new byte[client.SendBufferSize];
                int recv = 0;
                while (true){
                    recv = stream.Read(bytes, 0, client.SendBufferSize);
                    received += Encoding.UTF8.GetString(bytes, 0, recv);
                    if (received.EndsWith("\n")) break;
                }
                queue.Enqueue(received);
                                
#else
                // received = await reader.ReadLineAsync();
                received = reader.ReadLine();
#endif
                // ++msg_per_sec;
                // current_calculus_time = GetCurrentUnixTimestampMillis();
                // received += " MSG_PER_SEC " + msg_per_sec;
                // if (current_calculus_time - start_calculus_time > 1000){ // 1 seconde passée
                //     start_calculus_time = current_calculus_time;
                //     msg_per_sec = 0;
                // }
                // received += " TIME " + start_calculus_time + " " + current_calculus_time + " " + (current_calculus_time - start_calculus_time);

                // long received_time = GetCurrentUnixTimestampMillis();
                lastPacket = received;

                // Debug.Log(received);

                if(received.StartsWith("Hand")){
                    UnityMainThreadDispatcher._executionQueue.Enqueue(() =>{
                        
                        string[] str_content = received.Split(';');
                        
                        //Position - /!\ Repere Unity (Main gauche)
                        Vector3 position = new Vector3(
                            float.Parse(str_content[1],CultureInfo.InvariantCulture),
                            float.Parse(str_content[2],CultureInfo.InvariantCulture),
                            -float.Parse(str_content[3],CultureInfo.InvariantCulture));


                        //Euler Angles - /!\ Repere Unity (Main gauche)
                        Vector3 orientation = new Vector3(
                            -float.Parse(str_content[9],CultureInfo.InvariantCulture),
                            float.Parse(str_content[8],CultureInfo.InvariantCulture),
                            -float.Parse(str_content[10],CultureInfo.InvariantCulture));
                        
                        GameObject.Find("Optitrack").GetComponent<OptitrackManager>().SetPosition("Hand", position);
                        GameObject.Find("Optitrack").GetComponent<OptitrackManager>().setOrientation("Hand", orientation);
                        });
                // }
                }else if(received.StartsWith("Hand2")){
                    UnityMainThreadDispatcher._executionQueue.Enqueue(() =>{

                        string[] str_content = received.Split(';');
                        //Position - /!\ Repere Unity (Main gauche)
                        Vector3 position = new Vector3(
                            float.Parse(str_content[1],CultureInfo.InvariantCulture),
                            float.Parse(str_content[2],CultureInfo.InvariantCulture),
                            -float.Parse(str_content[3],CultureInfo.InvariantCulture)); 

                        //Euler Angles - /!\ Repere Unity (Main gauche)
                        Vector3 orientation = new Vector3(
                            -float.Parse(str_content[9],CultureInfo.InvariantCulture),
                            float.Parse(str_content[8],CultureInfo.InvariantCulture),
                            -float.Parse(str_content[10],CultureInfo.InvariantCulture));

                        GameObject.Find("Optitrack").GetComponent<OptitrackManager>().SetPosition("Hand", position);
                        GameObject.Find("Optitrack").GetComponent<OptitrackManager>().setOrientation("Hand", orientation);
                        });
                }
                /*else
                    queue.Enqueue(received);*/

                exchanging = false;
            }catch (Exception e){
                Debug.LogError(e.Message);
            }
        }
    }

    public void StopExchange(){
        exchangeStopRequested = true;

#if UNITY_EDITOR
        if (exchangeThread != null){
            connectionThread.Abort();
            exchangeThread.Abort();
            stream.Close();
            client.Close();
            writer.Close();
            reader.Close();

            stream = null;
            exchangeThread = null;
        }
#else
        if (exchangeTask != null){
            connectionTask.Wait();
            exchangeTask.Wait();
            socket.Dispose();
            writer.Dispose();
            reader.Dispose();

            socket = null;
            exchangeTask = null;
            connectionTask = null;
        }
#endif
        writer = null;
        reader = null;
    }


    public async void Send_Message(String message){
        try{
            if (writer != null){
                await writer.WriteLineAsync(message);
                await writer.FlushAsync();
            }
        }catch (Exception e){
            Debug.LogError(e.Message);
            // print("Connection Lost, waiting for connection...");
        }

    }

    public void OnDestroy(){
        StopExchange();
    }


    /*public void Update(){
        string localValue;
        while (queue.TryDequeue(out localValue))
        {
            // On traite un click sur le smartphone
            if (localValue.StartsWith("Click"))
            {
                debug_text.GetComponent<UpdateText>().content = localValue;
                MyPointer.GetComponent<PointerBehaviour>().OnClick();
            }
            // On traite une modification de l'angle de la parabole
            else if (localValue.StartsWith("Parabola"))
            {
                debug_text.GetComponent<UpdateText>().content = localValue;
                string resultString = Regex.Match(localValue, @"\d+").Value;
                MyPointer.GetComponent<PointerBehaviour>().ModifyAngle(Int32.Parse(resultString));
            }

        }
    }*/

}
