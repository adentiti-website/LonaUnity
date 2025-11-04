using System;
using System.Collections.Generic;
using UnityEngine;

/*--class representing a column of cards--*/
public class Column
{
    public int Number;
    public List<Card> shownCards;
    public List<Card> hiddenCards;

    public Column(int number)
    {
        Number = number;
        shownCards = new List<Card>();
        hiddenCards = new List<Card>();
    }

    //adding a shown card to the column
    public void AddCard(Card card)
    {
        shownCards.Add(card);
    }

    //adding a hidden card to the column
    public void AddHiddenCard(Card card)
    {
        hiddenCards.Add(card);
        //Debug.Log($"Card added {card.Value} {card.Suit} to column {Number}");
    }

    //deletes a shown card from the column
    public void RemoveCard(Card card)
    {
        shownCards.Remove(card);
    }

    //deletes a hidden card from the column
    public void RemoveHiddenCard(Card card)
    {
        hiddenCards.Remove(card);
    }

    //shows the last hidden card in the column
    public void ShowCard()
    {
        if (hiddenCards.Count > 0 && shownCards.Count == 0)
        {
            Card card = hiddenCards[hiddenCards.Count - 1];
            hiddenCards.Remove(card);
            shownCards.Add(card);
        }
    }

    //checking if the column is empty
    public bool IsEmpty()
    {
        return shownCards.Count == 0 && hiddenCards.Count == 0;
    }
}
