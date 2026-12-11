using UnityEngine;
using UnityEngine.InputSystem;

public class Movimiento : MonoBehaviour
{
    [Header("Configuración del movimiento")]
    public float velocidad = 5f;

    [Header("Configuración del mando")]
    [Range(0f, 1f)]
    public float zonaMuerta = 0.15f;

    private Rigidbody2D rb2D;
    private Vector2 movimiento;

    // Referencia al script de efectos de la mosca.
    private EfectosMosca efectos;

    // Animator de la mosca: con W / S (o el stick hacia arriba/abajo) sale la animacion de burbujas.
    private Animator animador;
    private static readonly int ParamBurbujas = Animator.StringToHash("burbujas");
    private bool tieneBurbujas;

    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        efectos = GetComponent<EfectosMosca>();

        animador = efectos != null && efectos.animator != null
            ? efectos.animator
            : GetComponentInChildren<Animator>();

        // Solo usar "burbujas" si el Animator tiene ese parametro
        tieneBurbujas = false;
        if (animador != null)
            foreach (AnimatorControllerParameter p in animador.parameters)
                if (p.nameHash == ParamBurbujas && p.type == AnimatorControllerParameterType.Bool)
                    tieneBurbujas = true;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            movimiento = Vector2.zero;
            return;
        }

        movimiento = Vector2.zero;

        // Controles del teclado.
        if (Keyboard.current != null)
        {
            movimiento.x =
                (Keyboard.current.dKey.isPressed ? 1 : 0) -
                (Keyboard.current.aKey.isPressed ? 1 : 0);

            movimiento.y =
                (Keyboard.current.wKey.isPressed ? 1 : 0) -
                (Keyboard.current.sKey.isPressed ? 1 : 0);
        }
                    
        if (Gamepad.current != null && Gamepad.current.added)
        {
            Vector2 joystick = Gamepad.current.leftStick.ReadValue();

            if (joystick.magnitude > zonaMuerta)
            movimiento = joystick;
        }
        

        // Evita que la velocidad diagonal sea superior.
        movimiento = Vector2.ClampMagnitude(movimiento, 1f);

        // Invertir controles si el efecto está activo.
        if (efectos != null && efectos.ControlesInvertidos)
        {
            movimiento = -movimiento;
        }

        // Burbujas al moverse arriba o abajo (W / S)
        if (animador != null && tieneBurbujas)
        {
            bool vertical = Mathf.Abs(movimiento.y) > 0.01f &&
                (efectos == null || !efectos.PartidaTerminada);
            animador.SetBool(ParamBurbujas, vertical);
        }

        // Cambiar la dirección visual de la mosca.
        if (movimiento.x != 0)
        {
            transform.localScale = new Vector3(
                Mathf.Sign(movimiento.x),
                1f,
                1f
            );
        }
    }

    private void FixedUpdate()
    {
        // Detener el movimiento si el juego está pausado.
        if (Time.timeScale == 0f)
        {
            rb2D.linearVelocity = Vector2.zero;
            return;
        }

        // Detener el movimiento si la partida terminó.
        if (efectos != null && efectos.PartidaTerminada)
        {
            rb2D.linearVelocity = Vector2.zero;
            return;
        }

        float multiplicador = 1f;

        // Aplicar los efectos que modifican la velocidad.
        if (efectos != null)
        {
            multiplicador = efectos.MultiplicadorVelocidad;
        }

        float velocidadHorizontal = movimiento.x < 0 ? velocidad * 1.15f : velocidad;

        rb2D.linearVelocity = new Vector2(movimiento.x * velocidadHorizontal * multiplicador, movimiento.y * velocidad * multiplicador);
    }
}