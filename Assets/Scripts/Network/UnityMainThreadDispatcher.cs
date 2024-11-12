using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.Utilities;

public class UnityMainThreadDispatcher : MonoBehaviour{
	// public GameObject text;
	// public GameObject smartphone;
	// public GameObject OptitrackScript;
	public static Queue<Action> _executionQueue = new Queue<Action>();
	private SocketConnection socketConnection;

	public string _host = "192.168.0.101";
	public string _port = "53000";

	private readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private long GetCurrentUnixTimestampMillis(){
		DateTime localDateTime, univDateTime;
		localDateTime = DateTime.Now;
		univDateTime = localDateTime.ToUniversalTime();
		return (long)(univDateTime - UnixEpoch).TotalMilliseconds;
	}

	private long prev_time = 0;
	private long curr_time = 0;

	public void Start(){
		PointerUtils.SetHandRayPointerBehavior(PointerBehavior.AlwaysOff);
		PointerUtils.SetGazePointerBehavior(PointerBehavior.AlwaysOff);

		socketConnection = new SocketConnection();
		// socketConnection.SocketText = SocketText;
		// socketConnection.smartphone = smartphone;
		// socketConnection.OptitrackScript = OptitrackScript;
		socketConnection._host = _host;
		socketConnection._port = _port;
		socketConnection.Init();
	}

	public void Update(){
		/*lock (_executionQueue)
		{*/
		/*curr_time = GetCurrentUnixTimestampMillis();
		long diff = curr_time - prev_time;
		text.GetComponent<UpdateText>().content = "Time : " + diff + " " + _executionQueue.Count;
		prev_time = curr_time;*/
		while (_executionQueue.Count > 0){
			//text.GetComponent<UpdateText>().content += "B";
			_executionQueue.Dequeue().Invoke();
		}
		//}
	}
}