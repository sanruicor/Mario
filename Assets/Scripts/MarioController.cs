using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MarioController : MonoBehaviour
{
    [SerializeField] private InputActionReference movementActionReference;
    [SerializeField] LayerMask groundLayerMask;
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float jumpForce = 7f;
    private float maxSpeed = 3f;
    private float actualSpeed = 0f;
    private float deceleracion = -7f;
    private float movementInput = 0f;
    private float movementDirection = 0f;
    private Vector3 raycastOrigin = new Vector3(0, -0.64f, 0);
    private bool isDying;
    private bool inmunity = false;
    private float inmunityTime = 8f;
    private float frozenTime = 0.8f;
    private float blinkFrequency = 4f;
    private float timeLastDefeat;
    private float timeLimit1 = 20f; // Mario empieza a parpadear en rojo
    private float timelimit2 = 23f;  //Mario se queda permanentemente en rojo
    private float timelimit3 = 25f;  // Mario muere de inanición


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        isDying = false;
        timeLastDefeat = 0;
        StartCoroutine(BlinkRed());
    }

    // Update is called once per frame
    void Update()
    {
        if (isDying)
        {
            return;
        }

        timeLastDefeat += Time.deltaTime;

        if (timeLastDefeat > timelimit2)
        {
            spriteRenderer.color = Color.red;
        }

        if (timeLastDefeat > timelimit3)
        {
            StartMarioDead();
            return;
        }

        if (IsGrounded())
        {
            // Leemos el valor del input de movimiento horizontal, que es un valor entre -1 y 1,
            // dependiendo de si el jugador está pulsando la tecla de movimiento a la izquierda o a la derecha
            movementInput = movementActionReference.action.ReadValue<Vector2>().x;

            if (movementInput == 0f || movementDirection * movementInput < 0)
            {
                //No hay ordenes de movimiento del usuario, o la orden es en sentido contrario
                //al movimiento de Mario. Siendo así, se continúa frenando
                animator.SetBool("Walking", false);
                animator.SetBool("Braking", true);
                if (actualSpeed > 0f)
                {
                    actualSpeed += deceleracion * Time.deltaTime;
                }
                else
                {
                    actualSpeed = 0f;
                    movementDirection = 0;
                    animator.SetBool("Braking", false);
                }
            }
            else
            {
                //El jugador está pulsando una tecla de movimiento en la misma dirección del movimiento de Mario
                //o Mario estaba parado. En ambos casos hay que hacer que Mario se mueva
                animator.SetBool("Walking", true);
                animator.SetBool("Braking", false);
                transform.localScale = new Vector3(-movementInput, 1, 1);
                actualSpeed = maxSpeed;
                movementDirection = movementInput;
            }
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            Jump();
        }
        else if (IsGrounded())
        {
            animator.SetBool("Jumping", false);
        }

        //Debug.Log($"[MarioController] Update actualSpeed {actualSpeed}");

        // Actualizamos la posición de Mario en función de su dirección de movimiento y velocidad
        transform.position += actualSpeed * movementDirection * Time.deltaTime * Vector3.right;
    }

    // Este método se llama desde el GameManager cuando Mario es derrotado por una tortuga
    // Hace que Mario se vuelva inmune durante un tiempo, parpadeando para indicar que no puede ser dañado
    public void StartInmunity()
    {
        Debug.Log("[MarioController] StartInmunity");
        spriteRenderer = GetComponent<SpriteRenderer>();
        inmunity = true;
        StartCoroutine(Blink());
        Invoke(nameof(EndInmunity), inmunityTime);
    }

    // Este método hace que Mario parpadee mientras está inmune
    private IEnumerator Blink()
    {
        Color maskColor = spriteRenderer.color;
        while (inmunity)
        {
            //Ajustamos el valor de transparencia en el SpriteRenderer, usando
            //el valor de la función SquareWave como valor de transparencia
            maskColor = spriteRenderer.color;
            maskColor.a = SquareWave(Time.time * blinkFrequency);
            spriteRenderer.color = maskColor;
            Debug.Log("[MarioController] Blink " + maskColor.a);
            yield return new WaitForSeconds(0.02f);
        }
        //Cuando acaba la inmunidad ponemos a Mario completamente opaco
        maskColor.a = 1f;
        spriteRenderer.color = maskColor;

    }

    // Este método hace que Mario parpadee en rojo durante un tiempo, para indicar que se está quedando sin energía
    private IEnumerator BlinkRed()
    {
        while (true)
        {
            if (timeLastDefeat >= timeLimit1 && timeLastDefeat < timelimit2)
            {
                // Cambiamos el color del spriteRenderer a rojo o a blanco siguiendo la función SquareWave
                if (SquareWave(Time.time * blinkFrequency) < 0.5f)
                {
                    spriteRenderer.color = Color.red;
                }
                else
                {
                    spriteRenderer.color = Color.white;
                }
            }
            yield return new WaitForSeconds(0.02f);
        }
    }

    private void EndInmunity()
    {
        Debug.Log("[MarioController] EndInmunity");
        inmunity = false;
    }

    private void Jump()
    {
        // Aplicamos una fuerza vertical al Rigidbody2D de Mario para hacer que salte
        rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
        animator.SetBool("Jumping", true);
    }

    private bool IsGrounded()
    {
        // Si Mario está saltando hacia arriba, no está tocando el suelo
        if (rb.linearVelocityY > 0)
        {
            return false;
        }
        // Para saber si Mario está tocando el suelo, lanzamos un raycast hacia abajo desde el centro de Mario
        Vector3 origin = transform.position + raycastOrigin;
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.05f, groundLayerMask);
        if (hit.collider != null)
        {
            return true;
        }
        return false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (inmunity)
        {
            Debug.Log("[MarioController] OnCollisionEnter2D Inmunity al rescate");
            return;
        }
        if (collision.gameObject.CompareTag("Turtle"))
        {
            TurtleController tc = collision.gameObject.GetComponent<TurtleController>();
            if (!tc.Inocua)
            {
                StartMarioDead();
            }
            else
            {
                tc.ThrowAway(transform.right * movementDirection);
                // Al derrotar una tortuga reinicio el contador de tiempo desde la última victoria
                // y reseteo el color del spriteRenderer para que Mario se vea de su color normal.
                timeLastDefeat = 0;
                spriteRenderer.color = Color.white;
            }
        }
    }

    private void StartMarioDead()
    {
        isDying = true;
        animator.SetBool("Frozen", true);
        actualSpeed = 0;
        Invoke(nameof(StartFalling), frozenTime);
        GetComponent<Collider2D>().enabled = false;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        rb.gravityScale = 0f;
        GameManager.instance.MarioDied();
    }

    private void StartFalling()
    {
        animator.SetBool("Falling", true);
        animator.SetBool("Frozen", false);
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.gravityScale = 1f;
        Destroy(gameObject, 3f);
    }

    // Esta función devuelve un valor entre 0 y 1 que sigue una forma de onda cuadrada, con una frecuencia determinada por el parámetro t
    private float SquareWave(float t)
    {
        return Mathf.Clamp(20 * MarioPingPong(t * 2) - 10, 0, 1);
    }

    // Esta función devuelve un valor entre 0 y 1 que sigue una forma de onda de ping pong, con una frecuencia determinada por el parámetro t
    private float MarioPingPong(float t)
    {
        return Mathf.PingPong(t * 2f, 1);
    }
}
