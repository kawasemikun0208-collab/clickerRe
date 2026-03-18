using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class Enemy : MonoBehaviour
{ static public float HP = 3;//てきのしょきHP
    private float Atack;//プレイヤーの攻撃力
    public ability data;//プレイヤー初期ステ
    public arms soubi;//ガチャアイテムの個数
    private int critical;//クリティカル率
    static public bool BossFlag;//ボス戦始めるよう
    private bool BossStage;//現在の対戦相手がボスかどうか
    static public bool BossClear;//ボス討伐成功
    static public int stage = 0;//ステージ数
    static private int a = 0;//リストの初期化用
    static public float CP;//クリティカル率
    static public float CD;//クリティカルダメージ
    private float BD;//現在の攻撃力
    static private float BHPe;//いっこまえのすてーじのてきのHP 
    private int DBr;//Rの個数
    private int DBsr;//SRの個数
    private int DBssr;//SSRの個数
    public AudioClip sound1;//通常攻撃
    public AudioClip sound2;//クリティカル
    public GameObject particle;//通常攻撃
    public GameObject particle2;//クリティカル
    AudioSource audioSource;//敵倒した後の歩行音１
    static public int O;//ジェムの数
    public GameObject prefabO;
    public GameObject OG;
    // private GameObject OG1;
    private int DropO;
    static public bool jem = false;
    MeshRenderer mesh;
    Vector3 pos;
    Vector3 GroundPos;
    Vector3 GroundPos2;
    public GameObject Ground;
    public GameObject Ground2;
    private bool die;
    public PlayableDirector BossSpon;
    

    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(-1, 0.3f, 0);
        Atack = data.StatusList[0].strength;
        DBr = soubi.ArmsList[6].Motikazu;
        DBsr = soubi.ArmsList[3].Motikazu;
        DBssr = soubi.ArmsList[0].Motikazu;
        CD = data.StatusList[0].clitD;
        CP = data.StatusList[0].clitP;
        pos = transform.position;
        GroundPos = Ground.transform.position;
        GroundPos2 = Ground2.transform.position;
        audioSource = GetComponent<AudioSource>();
        mesh = GetComponent<MeshRenderer>();
    }//HP・Stage 数のテキスト作り



    // Update is called once per frame
    public void damaged()
    {
        if (die == false)
        {
            BD = Mathf.Ceil(Atack + Scale.Strength + DBr * Scale.Strength / 10 + DBsr * Scale.Strength / 4 + DBssr * Scale.Strength / 2);
            critical = UnityEngine.Random.Range(1, 1000);
            if (critical <= 1 * CP * 10)//小数点第一位の確率まで対応
            {
                GameObject newParticle = Instantiate(particle);
                Destroy(newParticle.gameObject, 1.0f);
                HP -= Mathf.Ceil(BD + BD * CD / 100);
                audioSource.PlayOneShot(sound2);
                Debug.Log(BD + BD * CD / 100);
            }
            else
            {
                GameObject newParticle2 = Instantiate(particle2);
                //newParticle.Play();
                Destroy(newParticle2.gameObject, 1.0f);
                HP -= BD;
                audioSource.PlayOneShot(sound1);
                Debug.Log("nomal");
            }
        }
    }

    void Update()
    {
        if (HP <= 0)
        {
            Debug.Log(stage );
            Debug.Log((stage + 1) % 10+"%10" );
            if (BossSystem.Bosstime >= 0 && BossStage == true)
            {
                BossClear = true;
                BossStage = false;
                GetComponent<Renderer>().material.color = Color.red;
                Debug.Log("a");
            }
            
            if (BossSystem.BossLose == true)
            {
                HP = BHPe;//ボス戦の前のHPに戻す
                Scale.coin +=stage*2 ;
                GetComponent<Renderer>().material.color = Color.red;
                DropO = UnityEngine.Random.Range(1, 10);
                Debug.Log(BossSystem.BossLose+"a");
            } else if ((stage + 1) % 3 == 2)
            {
                GetComponent<Renderer>().material.color = Color.blue;
                HP = 0.001f;
                stage += 1;
                BossStage = true;
                BossAppear();
                Debug.Log("a");
            }
            else { 
            HP = 0.001f;
            stage += 1;
            Scale.coin += stage * 2 + 10000;
            GetComponent<Renderer>().material.color = Color.red;//敵倒したのがわかりやすいような演出検討
            DropO = UnityEngine.Random.Range(1, 10);
            Debug.Log(BossSystem.BossLose+"b");
                StartCoroutine(Die());
                die = true;
            }
            
        }
        if (DropO == 1)
        {
            
          GameObject OG1 = Instantiate(prefabO, new Vector3(pos.x, pos.y, pos.z), Quaternion.identity);
            StartCoroutine(JemDrop(OG1));
            //OG1.transform.position = Vector3.MoveTowards(OG1.transform.position, OG.transform.position, 2 * Time.deltaTime);
            DropO = 0;
            Debug.Log(DropO);
        }
        if (BossClear == true)
        {
            for(int i = 0; i < 5; i++)
            {
                GameObject OG1 = Instantiate(prefabO, new Vector3(pos.x, pos.y, pos.z), Quaternion.identity);
                StartCoroutine(JemDrop(OG1));
            }
            //BossClear= false;
        }
      


    }
   
    IEnumerator JemDrop(GameObject Jem)
    {while (true)
        {
            Jem.transform.position = Vector3.MoveTowards(Jem.transform.position, OG.transform.position, 4 * Time.deltaTime);
          //  Debug.Log(jem);
            if (jem == true)
            {
               
                break;
              
            }
          //  jem = false;
            yield return null;
        }
    }
     IEnumerator Die()
    {
        for (int i = 0; i < 128; i++)
        {
            GetComponent<Renderer>().material.color = GetComponent<Renderer>().material.color - new Color32(0, 0, 0, 2);
            pos.y -= 0.01f;
            transform.position = pos;
            yield return new WaitForSeconds(0.01f);
        }
        pos.x += 15.36f;
        pos.y = 0;
        transform.position = pos;
        CamMove.CamMoveFlag=true;
        if (BossStage == true)
        {
            BossSpon.Play();
        }
        GetComponent<Renderer>().material.color = GetComponent<Renderer>().material.color + new Color32(0, 0, 0, 255);
        yield return new WaitForSeconds(2.2f);
        if (Ground.transform.position.x >Ground2.transform.position.x)
        {
            Debug.Log("Move2");
            GroundPos2.x = GroundPos.x + 15.3f;
            Ground2.transform.position = GroundPos2;//背景の移動
        }
        else if (Ground.transform.position.x < Ground2.transform.position.x)
        {
            Debug.Log("Move");
            GroundPos.x = GroundPos2.x + 15.3f;
            Ground.transform.position = GroundPos;
        }
        if (BossStage == true)
        {
            if(ghost.DisableImage==true){
                HP = BHPe * 2;
                BossSpon.Stop();
                BossFlag = true;
            }
            
        }
        else { 
        HP = 3 + stage * stage + stage * 2;
        BHPe = HP; 
        }
        die = false;
    }
    private async UniTask BossAppear()
    {
        for (int i = 0; i < 128; i++)
        {
            GetComponent<Renderer>().material.color = GetComponent<Renderer>().material.color - new Color32(0, 0, 0, 2);//透明化
            pos.y -= 0.01f;
            transform.position = pos;
            await UniTask.Delay(10);//0.01秒待つ
        }
        pos.x += 15.36f;
        pos.y = 0;
        transform.position = pos;
        CamMove.CamMoveFlag = true;
        if (BossStage == true)
        {
            BossSpon.Play();
        }
        GetComponent<Renderer>().material.color = GetComponent<Renderer>().material.color + new Color32(0, 0, 0, 255);
        await UniTask.Delay(TimeSpan.FromSeconds(2.2f));
        if (Ground.transform.position.x > Ground2.transform.position.x)
        {
            Debug.Log("Move2");
            GroundPos2.x = GroundPos.x + 15.3f;
            Ground2.transform.position = GroundPos2;//背景の移動
        }
        else if (Ground.transform.position.x < Ground2.transform.position.x)
        {
            Debug.Log("Move");
            GroundPos.x = GroundPos2.x + 15.3f;
            Ground.transform.position = GroundPos;
        }
        await UniTask.WaitUntil(() =>ghost.DisableImage);
        HP = BHPe * 2;
        BossSpon.Stop();
        BossFlag = true;

    }
    private void Awake()
    {
        if (a == 0)
        {
            data.StatusList[0].clitD = 100;
            data.StatusList[0].clitP = 1;
            soubi.ArmsList[0].Motikazu = 0;
            soubi.ArmsList[1].Motikazu = 0;
            soubi.ArmsList[2].Motikazu = 0;
            soubi.ArmsList[3].Motikazu = 0;
            soubi.ArmsList[4].Motikazu = 0;
            soubi.ArmsList[5].Motikazu = 0;
            soubi.ArmsList[6].Motikazu = 0;
            soubi.ArmsList[7].Motikazu = 0;
            soubi.ArmsList[8].Motikazu = 0;
            a = 1;
        }
    }
    private void OnDisable()
    {
        if (BossSystem.BossLose == true)
        {
            stage -= 1;
            HP = BHPe;
            GetComponent<Renderer>().material.color = Color.red;
        }
    }
    public void BossRt()
    {
        GetComponent<Renderer>().material.color = Color.blue;
        HP = 0;
        stage += 1;
        HP = BHPe * 2;
        BossFlag = true;
        BossStage = true;
    }

}
