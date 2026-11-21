using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Card
{
    public string cardName;
    public int number;

    public GameObject prefab;
}

public class CardData : MonoBehaviour
{
    [Header("カード内容")]
    [SerializeField] private List<Card> cardList = new List<Card>();

    public List<Card> GetCardList()
    {
        return cardList;
    }
    private void Start()
    {
        
    }
}