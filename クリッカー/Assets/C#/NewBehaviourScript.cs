using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class NewBehaviourScript : MonoBehaviour
{
    public GameObject Cam;
  public GameObject Enem;
    public TextMeshProUGUI coin;
    public GameObject EnemyHp;
    public TextMeshProUGUI Jem;
    public TextMeshProUGUI Stage;
    public ability data;
    private Vector3 Pos;
    private Vector3 Pos2;

    // Start is called before the first frame update
    void Start()
    {
      Pos =  Cam.transform.position ;
        Pos2 = Enem.transform.position ;
       Debug.Log(Pos2.x);
       // coin.rectTransform.position = new Vector3 (50,180,0);
       // EnemyHp.rectTransform.position = new Vector3 (Pos2.x,Pos2.y+20,0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Scale.coin<=999)
        {
            coin.text = ""+ Scale.coin;
        }else if (1000 <= Scale.coin )
        {
            coin.text = "" + Scale.coin / 1000 + "k";
        }
        EnemyHp.GetComponent<TextMeshProUGUI>().text = "HP:"+Enemy.HP;
        Jem.text = "" + Enemy.O;
        Stage.text = "stage" + (Enemy.stage+1);
        if(Enemy.HP == 0.001f)
        {
            EnemyHp.SetActive(false);
        }
        else 
        { 
            EnemyHp.SetActive(true); 
        }
    }
    public void ChangeScene()
    {
        if (Enemy.HP != 0.001f)
        {
            data.StatusList[0].clitD = Enemy.CD;
            data.StatusList[0].clitP = Enemy.CP;
            SceneManager.LoadScene("Gatya");
        }
        
    }
}
