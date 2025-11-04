using System;
using System.Collections.Generic;
using UnityEngine;

/*-- main game class --*/
public class Game : MonoBehaviour
{
    static List<Card> deck = new List<Card>();
    static Column[] columns = new Column[7];
    static Move move;
    static CommandHandler commandHandler;
    static Stock stock;

    public static Foundation foundation = new Foundation();
    public Win win = new Win(foundation, columns);

    private int moveCounter = 0;

    void Start()
    {
        Debug.Log("\n\n****** Welcome to Solitaire! ******");
        Debug.Log("     >>>> Enter your move <<<<     \n\n");

        deck = CreateDeck();
        columns = CreateColumns();
        stock = new Stock(deck);
        move = new Move(columns, stock, foundation);
        commandHandler = new CommandHandler(move, columns, stock, foundation);

        Debug.Log("To see available commands type 'help'");
        Debug.Log("To end the game type 'exit'\n");

        // Shuffle deck multiple times for randomness
        ShuffleDeck();
        ShuffleDeck();
        ShuffleDeck();

        ManagingColumns();
        DisplayDeck();
        stock.DisplayStock();
        foundation.DisplayFoundation();

        Debug.Log($" >>>> Move nr {moveCounter}: <<<<<\n");
    }

    public Column[] CreateColumns()
    {
        Column[] columns = new Column[7];
        for (int i = 0; i < 7; i++)
        {
            columns[i] = new Column(i + 1);
        }
        return columns;
    }

    public void ShuffleDeck()
    {
        System.Random rand = new System.Random();
        for (int i = deck.Count - 1; i > 0; i--)
        {
            Card tempValue = deck[i];
            int f = rand.Next(0, i + 1);
            deck[i] = deck[f];
            deck[f] = tempValue;
        }
    }

    public List<Card> CreateDeck()
    {
        List<Card> deck = new List<Card>();
        string[] suits = { "Hearts", "Diamonds", "Clubs", "Spades" };
        for (int i = 1; i <= 13; i++)
        {
            foreach (string suit in suits)
            {
                deck.Add(new Card(i, suit));
            }
        }
        return deck;
    }

    public void ManagingColumns()
    {
        Debug.Log("\nSetting up columns...\n");
        int columnCount = 7;
        for (int i = 0; i < columnCount; i++)
        {
            columns[i].Number = i + 1;
            for (int j = 0; j <= i; j++)
            {
                if (deck.Count > 0)
                {
                    Card card = deck[0];
                    if (j == i)
                        columns[i].AddCard(card);
                    else
                        columns[i].AddHiddenCard(card);

                    deck.RemoveAt(0);
                }
            }
        }
        ShuffleDeck();
    }

    public void DisplayDeck()
    {
        int columnCount = 0;
        int maxRow = 0;
        string header = "";

        foreach (Column column in columns)
        {
            int totalCards = column.hiddenCards.Count + column.shownCards.Count;
            if (totalCards > maxRow)
                maxRow = totalCards;

            int tab = columnCount * 25 - header.Length;
            if (tab < 0)
                tab = 0;

            columnCount++;
            header += new string(' ', tab) + $"Column {columnCount}:";
        }

        Debug.Log(header);

        for (int row = 0; row < maxRow; row++)
        {
            string message = "";
            for (int i = 0; i < columnCount; i++)
            {
                int maxHiddenCards = columns[i].hiddenCards.Count;
                int maxShownCards = columns[i].shownCards.Count;

                if (row < maxHiddenCards)
                {
                    int messageLength = message.Length;
                    int tab = i * 25 - messageLength;
                    if (tab < 0)
                        tab = 0;
                    message += new string(' ', tab) + "XXXX (hidden)";
                    continue;
                }

                if (row - maxHiddenCards >= 0 && row - maxHiddenCards < maxShownCards)
                {
                    int messageLength = message.Length;
                    int tab = i * 25 - messageLength;
                    if (tab < 0)
                        tab = 0;

                    message += new string(' ', tab) +
                        $"{columns[i].shownCards[row - maxHiddenCards].Value} {columns[i].shownCards[row - maxHiddenCards].Suit}";
                }
            }
            Debug.Log(message);
        }
    }
}
