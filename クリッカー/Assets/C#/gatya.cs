using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.U2D;


public class gatya : MonoBehaviour
{
    public GameObject text;
    public GameObject StartB;
    public arms arms;
    public ability data;
    public GameObject RfB;
   
    public TextMeshProUGUI JemC;
    // Start is called before the first frame update
    void Start()
    {
        text.SetActive(false);
        RfB.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        JemC.text =""+ Enemy.O;

    }
    public void ChangeScene()
    {
       
        SceneManager.LoadScene("SampleScene");

    }
    public void Gatya()
    {
        if (Enemy.O>=5) { 
        int cyusen = Random.Range(1, 1000);
            if (1 <= cyusen && cyusen <= 15)
            {
                int cyusenSSR = Random.Range(1, 3);
                if (cyusenSSR == 1)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "SSR1";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.yellow;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[0].Motikazu += 1;
                }
                if (cyusenSSR == 2)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "SSR2";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.yellow;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[1].Motikazu += 1;
                }
                if (cyusenSSR == 3)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "SSR3";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.yellow;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[2].Motikazu += 1;
                }

            }
            else if (16 <= cyusen && cyusen <= 255)
            {
                int cyusenSR = Random.Range(1, 3);
                if (cyusenSR == 1)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "SR1";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.blue;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[3].Motikazu += 1;
                }
                if (cyusenSR == 2)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "SR2";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.blue;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[4].Motikazu += 1;
                }
                if (cyusenSR == 3)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "SR3";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.blue;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[5].Motikazu += 1;
                }
            }
            else if (256 <= cyusen && cyusen <= 1000)
            {
                int cyusenR = Random.Range(1, 3);
                if (cyusenR == 1)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "R1";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.gray;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[6].Motikazu += 1;
                }
                if (cyusenR == 2)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "R2";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.gray;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[7].Motikazu += 1;
                }
                if (cyusenR == 3)
                {
                    text.GetComponentInChildren<TextMeshProUGUI>().text = "R3";
                    text.GetComponentInChildren<TextMeshProUGUI>().color = Color.gray;
                    text.SetActive(true);
                    StartB.SetActive(false);
                    RfB.SetActive(true);
                    arms.ArmsList[8].Motikazu += 1;
                }
                Enemy.O -= 5;
            }else {

            }
        }
    }
    public void Reflesh()
    {
        text.SetActive(false);
        StartB.SetActive(true);
        RfB.SetActive(false);
    }
}
