using UnityEngine;

public class Musica_En_Area : MonoBehaviour
{
    public AudioSource areaMusica;

    public bool pauseOnExit = true;

    //Cuando el jugador entre en la zona (el triggerCollider) Se activa la musica de la zona
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && areaMusica !=null && !areaMusica.isPlaying)
        {
            areaMusica.Play();
        }
    }

    //Cuando el jugador sale de esta zona (el triggerCollider) la musica para
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player") && areaMusica !=null && areaMusica.isPlaying)
        {
            if (pauseOnExit)
            {
                areaMusica.Pause();
            }
            else
            {
                areaMusica.Stop();
            }
        }
    }
}
