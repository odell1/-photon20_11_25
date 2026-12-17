using UnityEngine;
using Photon.Pun;

// Va en el prefab "Ball". Cada jugador mueve solo su propia pelota con las flechas del teclado;
// el PhotonTransformView del prefab envía la posición al otro jugador.
public class BallController : MonoBehaviourPun
{
    [SerializeField] private float speed = 8f; // Velocidad (unidades por segundo)
    [SerializeField] private Color masterColor = Color.red;  // Pelota del creador de la sala
    [SerializeField] private Color guestColor = Color.blue;  // Pelota del otro jugador

    private Camera cam;

    void Start()
    {
        cam = Camera.main;

        // El color depende del dueño, así los dos jugadores ven los mismos colores
        bool isMasterBall = photonView.Owner != null && photonView.Owner.IsMasterClient;
        GetComponent<Renderer>().material.color = isMasterBall ? masterColor : guestColor;
    }//Start

    void Update()
    {
        // La pelota del otro jugador la mueve Photon, no nosotros
        if (!photonView.IsMine) return;

        // Con dos ventanas en el mismo PC, solo responde la que tiene el foco
        if (!Application.isFocused) return;

        // Flechas del teclado: -1, 0 o 1 en cada eje
        float x = 0;
        float y = 0;
        if (Input.GetKey(KeyCode.LeftArrow)) x -= 1;
        if (Input.GetKey(KeyCode.RightArrow)) x += 1;
        if (Input.GetKey(KeyCode.DownArrow)) y -= 1;
        if (Input.GetKey(KeyCode.UpArrow)) y += 1;

        // normalized evita que en diagonal vaya más rápido
        Vector3 direction = new Vector3(x, y, 0).normalized;
        transform.position = KeepOnScreen(transform.position + direction * speed * Time.deltaTime);
    }//Update

    // Impide que la pelota se salga de lo que ve la cámara (ortográfica)
    private Vector3 KeepOnScreen(Vector3 position)
    {
        float radius = transform.localScale.x / 2;
        float maxY = cam.orthographicSize - radius;
        float maxX = cam.orthographicSize * cam.aspect - radius;

        position.x = Mathf.Clamp(position.x, -maxX, maxX);
        position.y = Mathf.Clamp(position.y, -maxY, maxY);
        return position;
    }//KeepOnScreen

}//BallController
