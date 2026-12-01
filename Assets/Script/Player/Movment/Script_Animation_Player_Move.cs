using UnityEngine;

public class Script_Animation_Player_Move : MonoBehaviour
{
    private Animator _animator;// creamos un Animatror
    private Script_plaery_move _playerMovement; // acceso al Script_plaery_move

    int _indiceX;
    float x,y;
    bool jumpingAnimation;


    private void Awake()
    {
        _animator = GetComponent<Animator>(); // Accedemos al Animator y a este acceso lo llamamos _animator


        _playerMovement = GetComponent<Script_plaery_move>(); // conexion con Script_plaery_move 
    }   // _playerMovement es el nombre de la conexion con Script_plaery_move

    private void Update()
    {
        _indiceX = _playerMovement._posicionX; // cojo el indce del salto del vector de la direccion X
        

        x = _playerMovement._direccionPlayer[_indiceX]; // escojemon que valro del eje X queremos utilizar

        jumpingAnimation  = _playerMovement.jumping;// cojo el jumping del player 


        _animator.SetFloat("x", x); // ponemos en el x de animator el valor de la direccion de X de Script_plaery_move


        if (jumpingAnimation) {
           // Debug.Log("saltando");
            y = 1;// seteo el valor dl animator y en 1 
            _animator.SetFloat("y", y);
        }
        else
        {
           // Debug.Log("NO saltando");
            y = 0; // seteo el valor del animator y (vertical) em 1
            _animator.SetFloat("y", y);
        }
    }
}
