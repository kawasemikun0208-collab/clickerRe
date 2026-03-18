using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CamMove : MonoBehaviour
{
    public GameObject MCam;
   static public bool CamMoveFlag;
    private float CaMposX;
    private Vector3 CaMpos;
    [SerializeField] private float ASpeed;
    [SerializeField] private float Speed;
    public AudioClip walksound;
    public AudioSource audioSource;
    static bool MoveComplete;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();  
        
    }

    // Update is called once per frame
    void Update()
    {
        //if (Enemy.HP<=0)
        //{
          //  audioSource.Play();
        //}
        if(CamMoveFlag==true)
        {
            audioSource.Play();
            CaMpos = MCam.transform.position;
            MCam.transform.position = new Vector3(CaMpos.x+Time.deltaTime*7,CaMpos.y,CaMpos.z);
            Debug.Log(audioSource.clip);
           if(MCam.transform.position.x - CaMposX >= 15.3)
            {
                CaMposX = MCam.transform.position.x; 
                CamMoveFlag = false;
                 MoveComplete= trueÅ@;
                audioSource.Stop();
            }
        }
    }
}
