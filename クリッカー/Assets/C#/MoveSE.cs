using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSE : MonoBehaviour
{
    public AudioSource audi;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (CamMove.CamMoveFlag == true)
        {
            audi.Play();
            Debug.Log(audi.isPlaying);
        }

        if (CamMove.CamMoveFlag == false)
        {
            audi.Stop();
        }
    }
}
