using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

public class BossSystem : MonoBehaviour
{
    public GameObject timer;
    public GameObject LsButton;
    public GameObject RtButton;
    public GameObject Enem;
    public GameObject ToText;
    public GameObject UI;
    static public float Bosstime;
    static public bool BossLose;
    //private float BHP;
    // Start is called before the first frame update
    void Start()
    {
       timer.SetActive(false);
        LsButton.SetActive(false);
        RtButton.SetActive(false);
        ToText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Enemy.BossFlag == true)
        {
            RtButton.SetActive(false);
            Bosstime = 5;
            StartCoroutine(BossBattle());
            timer.SetActive (true);
           Enemy. BossFlag= false;

        }
        timer.GetComponent<TextMeshProUGUI>().text = "" + Bosstime.ToString("F2", CultureInfo.CurrentCulture);
    }
    IEnumerator BossBattle()
    {
        while (true)
        {
            Bosstime -= Time.deltaTime;
            //Debug.Log

            if(Enemy.BossClear==true)
            {
                BossLose = false;
                timer.SetActive(false);
                Enemy.BossClear = false;    
                break;
            }
            if (Bosstime <= 0)
            {
                BossLose = true;
                Enem.SetActive(false);
                UI.SetActive(false);
                ToText.SetActive(true);
                LsButton.SetActive(true);
                timer.SetActive(false);
               
                break;

            }
            yield return null;
        }
    }
    public void BossLo()
    {
        
        UI.SetActive(true);
        ToText.SetActive(false);
        LsButton.SetActive(false);
        Enem.SetActive(true);
        RtButton.SetActive(true);
        Enemy.HP = 0;
        
    }
}
