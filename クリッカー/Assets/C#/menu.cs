using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class menu : MonoBehaviour
{
    public int page;
    [SerializeField] GameObject ButtonPre;
    [SerializeField] GameObject Scrollview;
    [SerializeField] Transform ContentTra;
    // Start is called before the first frame update
    void Start()
    {
        page = 0;
    }

    // Update is called once per frame
    void Update()
    {
        for(int i = 0; i < 4; i++)
        {
            int index = i;
            var cloneDeck = (ButtonPre,ContentTra);
        }
    }
}
