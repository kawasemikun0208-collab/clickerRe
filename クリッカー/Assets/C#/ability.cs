using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/CreateStatusAsset")]
public class ability : ScriptableObject
{
 public List<status> StatusList = new  List<status> ();
}
[System.Serializable]
public class status
{
    public string Name;

    public float strength;
    public float clitD;
    public float clitP;

    public void OnEnable()
    {
      
    }
}
