/*
 *
 * Script: PolvoMovimiento.cs
 *
 * Descripcion:
 * Genera pequenas particulas de polvo cuando
 * el jugador camina o corre sobre terreno solido.
 *
 * El polvo no se genera cuando el jugador
 * esta quieto, saltando o en el aire.
 */

using UnityEngine;

public class PolvoMovimiento : MonoBehaviour
{
    // Configuracion del polvo
    [SerializeField] private LayerMask capaTerreno;
    [SerializeField] private float distanciaSuelo = 0.15f;
    [SerializeField] private float polvoCaminar = 15f;
    [SerializeField] private float polvoCorrer = 30f;

    // Componentes
    private ParticleSystem particulas;
    private Rigidbody2D rb;
    private Collider2D colliderPlayer;
    private Script_plaery_move movimiento;

    // Inicializacion
    void Start()
    {
        particulas = GetComponent<ParticleSystem>();

        rb = GetComponentInParent<Rigidbody2D>();

        colliderPlayer = GetComponentInParent<Collider2D>();

        movimiento = GetComponentInParent<Script_plaery_move>();

        // Inicialmente no generamos polvo
        particulas.Stop();
    }

    // Comprobacion del movimiento del jugador
    void LateUpdate()
    {
        // Detectamos si el jugador se mueve
        bool caminando = movimiento._posicionX == 1 ||
                         movimiento._posicionX == 3;

        bool corriendo = movimiento._posicionX == 2 ||
                         movimiento._posicionX == 4;

        // Comprobamos si esta sobre terreno solido
        bool enSuelo = DetectarSuelo();

        // Generamos polvo si existe movimiento real
        if (enSuelo && (caminando || corriendo) &&
            Mathf.Abs(rb.linearVelocityX) > 0.1f &&
            Mathf.Abs(rb.linearVelocityY) < 0.2f)
        {
            var emision = particulas.emission;

            if (corriendo)
            {
                emision.rateOverTime = polvoCorrer;
            }
            else
            {
                emision.rateOverTime = polvoCaminar;
            }

            // Activamos las particulas
            if (!particulas.isEmitting)
            {
                particulas.Play();
            }
        }
        else
        {
            // Detenemos la emision sin eliminar
            // las particulas que ya existen
            if (particulas.isEmitting)
            {
                particulas.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );
            }
        }
    }

    // Detecta si existe terreno debajo del jugador
    private bool DetectarSuelo()
    {
        Bounds limites = colliderPlayer.bounds;

        Vector2 origen = new Vector2(
            limites.center.x,
            limites.min.y + 0.05f
        );

        RaycastHit2D suelo = Physics2D.Raycast(
            origen,
            Vector2.down,
            distanciaSuelo,
            capaTerreno
        );

        // Visualizamos el rayo durante las pruebas
        Debug.DrawRay(
            origen,
            Vector2.down * distanciaSuelo,
            Color.green
        );

        return suelo.collider != null &&
               !suelo.collider.isTrigger;
    }
}