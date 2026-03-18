using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "arms", menuName = "ScriptableObjects/CreateArmsAsset")]

public class arms : ScriptableObject
{
   public List<arm> ArmsList = new List<arm>();
}
[System.Serializable]

public class arm
{
    public string Name;
    public int Motikazu;
    public Sprite IR;
}
