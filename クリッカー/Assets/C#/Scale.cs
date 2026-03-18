using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scale : MonoBehaviour
{
    static public float Strength =1;
    static public float coin;
    static public int SLv =1;
    static public int SLvC;
   static  public int SC;
    // Start is called before the first frame update
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("s");
        
    }
    public void strengthScale()
    {
        coin -= SLv * 3 + 1;
        Debug.Log(coin);//coinの量のテキスト作り
        if (SLvC == 9)
        {
            SC += 1;
        }
        Strength += SC * SC + 1;
        SLv += 1;
        SLvC += 1;
        Debug.Log(SLv);
        Debug.Log(SC);
    }
}
