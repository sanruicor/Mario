using UnityEngine;

public class CameraController : MonoBehaviour {
    [SerializeField] Transform playerTransform;
    public Transform PlayerTransform { get { return playerTransform; } set { playerTransform = value;} }
    private float minX = -4.3f;
    private float maxX = 4.3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update() {
        if(playerTransform != null) {
            // Clampeamos la posición de la cámara para que no se salga del nivel
            Vector3 newPosition = transform.position;
            // La posición x de la cámara se ajusta a la posición x del jugador, pero se clampea entre minX y maxX
            newPosition.x = Mathf.Clamp(playerTransform.position.x, minX, maxX);
            transform.position = newPosition;
        }
    }
}
