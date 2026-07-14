using System;
using Mirror;
using UnityEngine;

public class DisconnectOnExit : MonoBehaviour
{
    private void OnDisable()
    {
        //NetworkManager.singleton.StopClient();
    }
}
