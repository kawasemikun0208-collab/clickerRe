using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using  UnityEngine.UI;
using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using System;

using static UnityEditor.PlayerSettings;

public class ghost : MonoBehaviour
{
    static public bool DisableImage;
    // Start is called before the first frame update
    void Start()
    {
        DisableImage = false;
        ghos();
    }

    // Update is called once per frame
    void Update()
    {
       
       
    }

    private  async UniTask ghos()
    {
        for (int i = 0; i< 128; i++)
        {
            GetComponent<Image>().color = GetComponent<Image>().color - new Color32(0, 0, 0, 2);
            await UniTask.Delay(100);
        }
    }
    private void OnDisable()
    {
        GetComponent<Image>().color = GetComponent<Image>().color + new Color32(0, 0, 0, 255);
        DisableImage = true;
    }
    private void OnEnable()
    {if(DisableImage==true)
        {
            GetComponent<Image>().color = GetComponent<Image>().color + new Color32(0, 0, 0, 255);
        }
       
        DisableImage = false;
        ghos();
    }
}
