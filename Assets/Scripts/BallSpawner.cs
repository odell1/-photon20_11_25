using UnityEngine;
using Photon.Pun;

// Va en un objeto vacío de la escena "Pelotas". Cada jugador crea su propia pelota al entrar.
public class BallSpawner : MonoBehaviour
{
    [SerializeField] private string ballPrefabName = "Ball"; // Prefab en Assets/Resources
    [SerializeField] private float startX = 3f;

    void Start()
    {
        if (!PhotonNetwork.InRoom)
        {
            Debug.LogWarning("No estás en una sala: inicia el juego desde la escena Cortinilla.");
            return;
        }//if

        // El creador de la sala empieza a la izquierda y el otro jugador a la derecha
        float x = PhotonNetwork.IsMasterClient ? -startX : startX;

        // PhotonNetwork.Instantiate crea la pelota en los dos ordenadores
        PhotonNetwork.Instantiate(ballPrefabName, new Vector3(x, 0, 0), Quaternion.identity);
    }//Start

}//BallSpawner
