using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class scrollView : MonoBehaviour
{
    [SerializeField] GameObject ButtonPre;
    [SerializeField] GameObject Scrollview;
    [SerializeField] Transform ContentTra;
    public List<int> status = new List<int>();
    private List<string> statusList= new List<string>();
    private int scale =-1; 
    private int SLv;
    private int SLvC;
    private int SC;
    private int CDLv;
    private int CPLv;
    public Transform pos;
    // Start is called before the first frame update
    void Start()
    {
        statusList.Clear();
        statusList.Add("攻撃力");
        statusList.Add("クリティカルダメージ");
        statusList.Add("クリティカル率");
        statusList.Add("バーを閉じる");
        status.Clear();
        status.Add(0);
        status.Add(0);
        status.Add(0);
        
        Debug.Log(status.Count);
        for (int i=0; i < status.Count+1; i++)
        {
            int index = i;
            var cloneDeck = Instantiate(ButtonPre, ContentTra);
           cloneDeck.GetComponentInChildren<TextMeshProUGUI>().text = statusList[i];
            cloneDeck.GetComponent<Button>().onClick.AddListener(() => scale =index);//ステータス上昇用のボタン生成とどのボタンが押されたかの感知
        }
        Debug.Log(status.Count);
    }

    // Update is called once per frame
    void Update()
    {
        if (scale == 0 && Scale.coin > SLv * 3 + 1) {
            Scale.coin -= SLv * 3 + 1+SC*SC;
            Debug.Log(Scale.coin/1000);
            if (SLvC == 9)
            {
                SC += 1;
                Scale.Strength = Scale.Strength * 1.5f;
                SLv += 1;
                SLvC = 0;
            }
            else {
                Scale.Strength += SC * SC + 1;
            }
            SLv += 1;
            SLvC += 1;
            Debug.Log(SLv);
            Debug.Log(SC);
            scale = -1;
        }else if(scale == 0&&Scale.coin<SLv*3+1) { Debug.Log("所持金が足りないよ");
            scale = -1;
        }
        if(scale == 1&&Scale.coin>CDLv*3+1)
        {
         Scale.coin -= CDLv*3+1;
            Enemy.CD = Enemy.CD + 10;
            CDLv += 1;
            scale = -1;
        }
        else if(scale == 1 && Scale.coin < CDLv * 3 + 1) { Debug.Log("所持金が足りないよ");
            scale = -1;
        }
        if (scale == 2 && Scale.coin >= Mathf.Pow(10, CPLv))
        {
            Scale.coin -= Mathf.Pow(10,CPLv);
            Enemy.CP = Enemy.CP + 1;
            CPLv += 1;
                scale = -1;
        }else if(scale == 2 && Scale.coin < Mathf.Pow(10, CPLv))
        {
            Debug.Log("所持金が足りないよ");
            scale = -1;
        }
        if (scale == 3)
        {
          Scrollview.SetActive(false);
        var cloneB = Instantiate(ButtonPre,pos);
            cloneB.GetComponent<Button>().onClick.AddListener(()=> Scrollview.SetActive(true));
            cloneB.GetComponent<Button>().onClick.AddListener(() => Destroy(cloneB));
            scale = -1;
                
        }
    }
}
