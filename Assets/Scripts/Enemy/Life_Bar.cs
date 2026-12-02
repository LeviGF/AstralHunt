using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Diagnostics;
using UnityEngine.UI;

public class Life_Bar : MonoBehaviour
{
    [SerializeField] public Image barImage; //Aqui va la imagen de vara de vida
    private BossLife BossLife;
    //private float vidaMax;

    void Start()
    {
        BossLife = GameObject.Find("Boss").GetComponent<BossLife>();
    }

    public void UpdateLifeBar(float vida, float vidaMax)
    {
        barImage.fillAmount = vida / vidaMax;
    }

}
