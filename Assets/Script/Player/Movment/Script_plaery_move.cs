using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Script_plaery_move : MonoBehaviour
{

    public  float[] _direccionPlayer = { 0f,0.5f, 1f,-0.5f,-1f };// vecto fuerza de x
    public float[]  _direccionJump = { 0f,4.5f,8f };

    public  int _posicionX = 0;
    public int _posicionY = 0;

   [SerializeField] public bool jumping = false;



    [SerializeField]
    float speed = 5f;


   // private Script_Animation_Player_Move _playerAnimation;


    Rigidbody2D rb;
    Animator ator;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ator = GetComponent<Animator>();
        //_playerAnimation = GetComponent<Script_Animation_Player_Move>();
    }

    // Update is called once per frame
    void Update()
    {
        _posicionX = 0;
        _posicionY = 0;


        ator.SetFloat("speedX", rb.linearVelocityX);
        ator.SetFloat("speedY", rb.linearVelocityY);

        Vector2 velocity = new Vector2(0f, 0f);

        if (Keyboard.current.dKey.isPressed)
        {
            
            if (Keyboard.current.leftShiftKey.isPressed)
            {
                _posicionX = 2;
                velocity.x = speed * _direccionPlayer[_posicionX];
                Debug.Log("corriendo derecha");
            }
            else 
            {
                _posicionX = 1;
                velocity.x = speed * _direccionPlayer[_posicionX];
                Debug.Log("caminando derecha");
            }
        }


        if (Keyboard.current.aKey.isPressed)
        {
            if (Keyboard.current.leftShiftKey.isPressed)
            {
                _posicionX = 4;
                velocity.x = speed * _direccionPlayer[_posicionX];
                Debug.Log("corriendo izquierda");
            }
            else
            {
                _posicionX = 3;
                velocity.x = speed * _direccionPlayer[_posicionX];
                Debug.Log("caminando izquierda");
            }
        }   

        velocity.y = rb.linearVelocityY;

        //Here comprobamos el jumping
        //solo jumpeamos si no se está jumpeando ya

        if (jumping)//---------lo e cambiado de orden
        {
            if (rb.linearVelocityY <= 0f)
            {
                Debug.Log("cambio de estado");
                jumping = false;

            }
        }

        if (!jumping) { 

            if (Keyboard.current.wKey.wasPressedThisFrame)
            { 


                jumping = true;
                
                _posicionY = 1;
                velocity.y = _direccionJump[_posicionY];
                //Debug.Log("Saltando");
            }
            else
            {

                if (Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    jumping = true;
                    
                    _posicionY = 2;
                    velocity.y = _direccionJump[_posicionY];
                    //Debug.Log("mega salto");

                }
            }
        }

        // el if de arriba estaba aqui 
       


        rb.linearVelocity = velocity;

    }

}
