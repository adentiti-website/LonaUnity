using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/*--class responsible for moves--*/
public class Move
{
    private Column[] Columns;
    private Stock stock;
    private Foundation foundation;

    public Move(Column[] columns, Stock Stock, Foundation Foundation)
    {
        Columns = columns;
        stock = Stock;
        foundation = Foundation;
    }

    // methods for moving cards
    public void moveCardColumn(int from, int to, int amount)
    {
        CheckAddToColumn(from, to, amount);
    }

    public void moveCardStock(int to)
    {
        if (stock.waste.Count == 0)
        {
            Debug.Log("No uncovered cards in stock!");
            return;
        }
        Card card = stock.waste[stock.waste.Count - 1];
        CheckAddToColumnFromStock(card, to);
    }

    public void moveCardToFoundation(int from, string to)
    {
        Column fromColumn = Columns[from];
        if (fromColumn.shownCards.Count == 0)
        {
            Debug.Log("Can't move card from empty column!");
            return;
        }
        Card card = fromColumn.shownCards.Last();
        foundation.AddCard(card, to, fromColumn);
    }

    // checking if the column is empty
    public void CheckAddToColumn(int from, int to, int amount)
    {
        Column fromColumn = Columns[from];
        Column toColumn = Columns[to];

        if (amount <= 0 || amount > fromColumn.shownCards.Count)
        {
            Debug.Log("Invalid number of cards to move!");
            return;
        }

        List<Card> cardsToMove = fromColumn.shownCards.Skip(fromColumn.shownCards.Count - amount).ToList();
        Card firstCard = cardsToMove.First();

        if (toColumn.shownCards.Count == 0)
        {
            if (firstCard.Value != 13)
            {
                Debug.Log("Can't move card to empty column!");
                return;
            }
        }
        else
        {
            Card topCard = toColumn.shownCards.Last();
            bool differentColorRed = (firstCard.Suit == "Hearts" || firstCard.Suit == "Diamonds") != (topCard.Suit == "Hearts" || topCard.Suit == "Diamonds");
            bool differentColorBlack = (firstCard.Suit == "Clubs" || firstCard.Suit == "Spades") != (topCard.Suit == "Clubs" || topCard.Suit == "Spades");

            if ((!differentColorRed && !differentColorBlack) || firstCard.Value != topCard.Value - 1)
            {
                Debug.Log("Can't move card to this column!");
                return;
            }
        }

        foreach (Card card in cardsToMove)
        {
            toColumn.AddCard(card);
            fromColumn.RemoveCard(card);
        }
        fromColumn.ShowCard();
    }

    // checks if you can move cards from stock to column
    public void CheckAddToColumnFromStock(Card card, int to)
    {
        Column toColumn = Columns[to];

        if (toColumn.shownCards.Count == 0)
        {
            if (card.Value != 13)
            {
                Debug.Log("Can't move card to empty column!");
                return;
            }
        }
        else
        {
            Card topCard = toColumn.shownCards.Last();
            bool differentColorRed = (card.Suit == "Hearts" || card.Suit == "Diamonds") != (topCard.Suit == "Hearts" || topCard.Suit == "Diamonds");
            bool differentColorBlack = (card.Suit == "Clubs" || card.Suit == "Spades") != (topCard.Suit == "Clubs" || topCard.Suit == "Spades");

            if ((!differentColorRed && !differentColorBlack) || card.Value != topCard.Value - 1)
            {
                Debug.Log("Can't move card to this column!");
                return;
            }
        }

        toColumn.AddCard(card);
        stock.RemoveCard(card);
    }
}
