using UnityEditor.Callbacks;
using UnityEditor.MPE;
using UnityEngine;

public class TurtleController : MonoBehaviour {
    [SerializeField] private Transform turtleHead;

    private Rigidbody2D rb;
    private float speed = 1.8f;
    private float movementDirection;
    private float previousDirection;
    SpriteRenderer spriteRenderer;
    private bool teleportInmune = false;
    private bool inocua = false;
    public bool Inocua => inocua;
    private float teleportInmuneTime = 2f;
    Animator animator;
    

    void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        movementDirection = Mathf.Sign (transform.position.x);
                
        if(movementDirection < 0) {
            //Si la tortuga está a la izquierda de la pantalla, hai que hacer un cambio de direccion completo, 
            //incluyendo cambiar la orientación visual de la tortuga
            Reverse();
        } else {
            //Si la tortuga está a la derecha de la pantalla, simplemente hay que cambiar la dirección de movimiento
            //para que sea hacia la izquierda, pero sin llamar a Reverse() para cambiar la orientación visual
            movementDirection = -movementDirection;
        }
        
    }

    void Update() {
        // Actualizamos la posición de la tortuga en función de su dirección de movimiento y velocidad
        transform.position += speed * movementDirection * Time.deltaTime * Vector3.right;   
    }

    void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.CompareTag("TeleportDetector") && ! teleportInmune) {
            //Buscar el componente TeleportDetector, para que de la referencia a la posición destino
            TeleportDetector td = other.GetComponent<TeleportDetector>();
            transform.position = td.target.position;
            //Comprobamos si el teleport nos dice que debemos cambiar la direccion del movimiento
            if(td.reverseMovement) {
                Reverse();
            }
            //Al hacer un teletransporte la tortuga será inmune y no responderá a otros teletrasportes por un cierto periodo de tiempo
            teleportInmune = true;
            Invoke(nameof(GetTeleportSensible), teleportInmuneTime);
        }

        if(other.gameObject.CompareTag("Player")) {
            //Choque con el colisionador de Mario que tumba a tortuga
            GetUpsideDown();
        }
    }

    // Este método se llama desde la animación de volteo de la tortuga, al llegar a un punto concreto de la animación
    // para que el momento de la animación en el que la tortuga queda completamente tumbada, sea el momento en el que se considera que la tortuga está tumbada
    private void GetUpsideDown() {
        inocua = true;
        movementDirection = 0;
        rb.AddForce(Vector3.up * 2f, ForceMode2D.Impulse);
        animator.SetBool("Flipping", true);
    }

    private void GetTeleportSensible() {
        teleportInmune = false;
    }

    // Este método se encarga de invertir la dirección de movimiento de la tortuga,
    // así como de cambiar su orientación visual para que parezca que está dando la vuelta
    private void Reverse() {
        movementDirection = -movementDirection;
        spriteRenderer.flipX = movementDirection>0;
        Vector3 headPosition = turtleHead.localPosition;
        headPosition.x = -headPosition.x;
        turtleHead.localPosition = headPosition;
    }

    public void RestartWalking() {
        movementDirection = previousDirection;
        Reverse();
        animator.SetBool("TurningAround", false);
        //Al cambiar de direccion hacemos la tortuga de nuevo sensible a los teleport, en caso de que no lo estuviera
        GetTeleportSensible();
    }

    public void HeadCollision(Collision2D other)  {
        //Debug.Log("HeadCollision");
        previousDirection = movementDirection;
        movementDirection = 0;
        animator.SetBool("TurningAround", true);
    }

    // Este método se llama desde la animación de cambio de dirección, al llegar a un punto concreto de la animación
    // para que el momento de la animación en el que la tortuga está completamente de espaldas,
    // sea el momento en el que se considera que la tortuga ha dado la vuelta
    public void ThrowAway(Vector3 initialImpulse) {
        Collider2D[] colliders = GetComponents<Collider2D>();        
        foreach(Collider2D c in colliders) {
            c.enabled = false;            
        }
        rb.AddForce(initialImpulse * 4F, ForceMode2D.Impulse);
    }
}
