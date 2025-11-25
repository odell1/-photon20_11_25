using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//Añadimos las dependencias
using Photon.Pun;
using Photon.Realtime;

public class Connection : MonoBehaviourPunCallbacks
{
    // Start is called before the first frame update
    void Start()
    {
        PhotonNetwork.ConnectUsingSettings();//Que se conecte usando las appid
        PhotonNetwork.AutomaticallySyncScene=true;//Para que actualize la escena automáticamente
    }//Start

    // Update is called once per frame
    void Update()
    {
        if(PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.PlayerCount > 1)
        {
            PhotonNetwork.LoadLevel(1);//-->Ojete! esto instancia la siguiente escena en Photon
            Destroy(this); // Eliminamos esta escena

        }//if
    }//Update


    //Método del botón de conectarse
    public void ButtonConnect()
    {
        RoomOptions options = new RoomOptions() { MaxPlayers = 2 };//Número máximo de jugadores ¡porque yo lo valgo! 2
        PhotonNetwork.JoinOrCreateRoom("Moncloa", options, TypedLobby.Default);
    }//ButtonConnect

    override
    public void OnJoinedRoom()
    {
        Debug.Log("¡Soy un campeón! me he conseguido conectar a la sala "+PhotonNetwork.CurrentRoom.Name);
        Debug.Log("Hay... " + PhotonNetwork.CurrentRoom.PlayerCount);
        
    }//OnJoinedRoom

    override
    public  void OnConnectedToMaster()
    {
        Debug.Log("¡¡¡¡¡¡¡ Conectado al máster !!!!!!!!");
    }//OnConnectedToMaster

}//Connection
