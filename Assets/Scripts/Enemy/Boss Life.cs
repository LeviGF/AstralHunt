using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;

public class BossLife : MonoBehaviour
{
    [SerializeField] private float vidaMax; 
    [SerializeField] private Life_Bar lifeBar;
    private float vida; 

    public string desbloquear;

    private void Start()
    {
        vida = vidaMax;
        lifeBar.UpdateLifeBar(vidaMax, vida);
    }

    //public void TomarDaño(float CantidadDaño)
    public void TomarDañoBoss(float CantidadDaño)
    {
        //float damageDuration = 0.1f;
        vidaMax -= CantidadDaño;
        lifeBar.UpdateLifeBar(vidaMax, vida);

        if (vidaMax <= 0)
        {
            Dead();
        }
    }

    private void Dead()
    {
        Destroy(gameObject);

        SceneManager.LoadScene(desbloquear);
    }
}
