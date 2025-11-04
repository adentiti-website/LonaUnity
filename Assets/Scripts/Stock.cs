using System;
using System.Collections.Generic;
using UnityEngine;

/*--class representing a stock pile of cards--*/
public class Stock
{
    public List<Card> cards;
    public List<Card> waste = new List<Card>();

    public Stock(List<Card> Cards)
    {
        cards = Cards;
    }

    //adds a card to the stock
    public void AddCard(Card card)
    {
        cards.Add(card);
    }

    //removes a card from the stock
    public void RemoveCard(Card card)
    {
        cards.Remove(card);
    }

    //adds a card to the waste pile, removing it from the stock
    public void AddWaste(Card card)
    {
        cards.Remove(card);
        waste.Add(card);
    }

    //resets the waste pile, moving all cards back to the stock and shuffling them
    public void ResetWaste()
    {
        foreach (Card card in waste)
        {
            cards.Add(card);
        }
        ShuffleCards();
        waste.Clear();
    }

    //shuffles the cards in the stock
    public void ShuffleCards()
    {
        System.Random rand = new System.Random();
        for (int i = cards.Count - 1; i > 0; i--)
        {
            Card tempValue = cards[i];
            int f = rand.Next(0, i + 1);
            cards[i] = cards[f];
            cards[f] = tempValue;
        }
    }

    //proceed to the next card in the stock, adding the previous one to the waste pile
    public void NextCard()
    {
        if (cards.Count > 0)
        {
            Card card = cards[0];
            cards.RemoveAt(0);
            waste.Add(card);
        }
        else
        {
            ResetWaste();
        }
    }

    //displaying stock pile
    public void DisplayStock()
    {
        Debug.Log("\n\nStock Pile:");
        string stockOutput = "";
        foreach (Card card in cards)
        {
            stockOutput += "XXXX ";
        }
        Debug.Log(stockOutput + "\n");
        DisplayWaste();
    }

    //displaying the waste pile
    public void DisplayWaste()
    {
        Debug.Log("\n\nWaste Pile:");
        string wasteOutput = "";
        foreach (Card card in waste)
        {
            wasteOutput += $"{card.Value} {card.Suit} ";
        }
        Debug.Log(wasteOutput + "\n");
    }
}
