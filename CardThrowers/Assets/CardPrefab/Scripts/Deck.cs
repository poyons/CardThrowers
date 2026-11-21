using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Deck : MonoBehaviour
{
    private List<Card> cards;
    public void CreateDeck(List<Card> cardList)
    {
        cards = new List<Card>(cardList);
    }
    public void Shuffle()
    {

    }
}
