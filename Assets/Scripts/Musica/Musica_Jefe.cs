using UnityEngine;

public class Musica_Jefe : MonoBehaviour
{
    public AudioSource areaMusica;

    //La otra banda sonora
    public GameObject Desabilitar;
    public GameObject Desabilitar2;
    public GameObject Boss;
    //public GameObject BossBarraDeVida;

    public bool pauseOnExit = true;

    //Cuando el jugador entre en la zona (el triggerCollider) Se activa la musica de la zona
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && areaMusica != null && !areaMusica.isPlaying)
        {
            areaMusica.Play();
            
            //Desabilita los objetos donde se encuentra la banda sonora
            Desabilitar.SetActive(false);
            Desabilitar2.SetActive(false);
            Boss.SetActive(true);
            //BossBarraDeVida.SetActive(true);
        }
    }

}
