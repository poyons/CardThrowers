using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]public  List<GameObject> players = new List<GameObject>();
    void Start()
    {
        players.AddRange(GameObject.FindGameObjectsWithTag("Player"));
    }
    void Update()
    {
        
    }

}
