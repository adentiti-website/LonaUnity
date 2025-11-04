using System;
using System.Collections.Generic;
using UnityEngine;

/*--class representing the foundation--*/
public class Foundation
{
    public class Pile
    {
        public string suit;
        public List<Card> cards = new List<Card>();

        public Pile(string Suit)
        {
            suit = Suit;
        }

        public void Add(Card card)
        {
            cards.Add(card);
        }

        public void Remove(Card card)
        {
            cards.Remove(card);
        }
    }

    public string[] suits = { "Hearts", "Diamonds", "Clubs", "Spades" };

    public Pile hearts = new Pile("Hearts");
    public Pile diamonds = new Pile("Diamonds");
    public Pile clubs = new Pile("Clubs");
    public Pile spades = new Pile("Spades");
    public List<Pile> allCards;

    public Foundation()
    {
        allCards = new List<Pile>
        {
            hearts,
            diamonds,
            clubs,
            spades
        };
    }

    //adds a card to the foundation
    public void AddCard(Card card, string suitName, Column fromColumn)
    {
        suitName = suitName.Trim();
        int pile = Array.IndexOf(suits, suitName);

        if (pile == -1)
        {
            Debug.Log("Can't add card to foundation\n");
            return;
        }

        if (allCards[pile].cards.Count == 0 && card.Value == 1 && card.Suit == suitName)
        {
            allCards[pile].Add(card);
            fromColumn.RemoveCard(card);
            if (fromColumn.shownCards.Count == 0 && fromColumn.hiddenCards.Count > 0)
            {
                fromColumn.ShowCard();
            }
        }
        else if (allCards[pile].cards.Count == 0 && card.Value != 1)
        {
            Debug.Log("Can't add card to foundation\n");
        }
        else
        {
            if (card.Value == allCards[pile].cards.Count + 1 && card.Suit == suitName)
            {
                allCards[pile].Add(card);
                fromColumn.RemoveCard(card);
                if (fromColumn.shownCards.Count == 0 && fromColumn.hiddenCards.Count > 0)
                {
                    fromColumn.ShowCard();
                }
            }
            else
            {
                Debug.Log("Can't add card to foundation\n");
            }
        }
    }

    //removes a card from the foundation
    public void RemoveCard(Card card, string suitIndex)
    {
        suitIndex = suitIndex.Trim();
        int pile = Array.IndexOf(suits, suitIndex);
        if (allCards[pile].cards.Count == 0)
        {
            Debug.Log("Can't remove card from empty foundation!\n");
            return;
        }
        allCards[pile].Remove(card);
    }

    //displaying the foundation
    public void DisplayFoundation()
    {
        Debug.Log("\nFoundation:");
        foreach (Pile pile in allCards)
        {
            Debug.Log(pile.suit + ":");
            foreach (Card card in pile.cards)
            {
                Debug.Log($"- {card.Value} {card.Suit}");
            }
            if (pile.cards.Count == 0)
            {
                Debug.Log("- empty");
            }
        }
        Debug.Log("\n");
    }

    //checking if the player has won
    public bool IsComplete()
    {
        return hearts.cards.Count == 13 &&
               diamonds.cards.Count == 13 &&
               clubs.cards.Count == 13 &&
               spades.cards.Count == 13;
    }
}
