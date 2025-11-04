using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/*--class interpreting commands given by the player--*/
public class CommandHandler
{
    private Move move;
    private Column[] columns;
    private Foundation foundation;
    private Stock stock;

    public CommandHandler(Move Move, Column[] Columns, Stock Stock, Foundation Foundation)
    {
        move = Move;
        columns = Columns;
        stock = Stock;
        foundation = Foundation;
    }

    // method for handling commands entered by the player
    public void handleCommand(string input)
    {
        try
        {
            string[] commandParts = input.Split(' ');
            int from;
            int to;
            int amount;

            if (commandParts[0] == "mv")
            {
                if (commandParts[1] == "stock")
                {
                    to = int.Parse(commandParts[2]) - 1;
                    move.moveCardStock(to);
                }
                else if (commandParts[1] == "foundation")
                {
                    from = int.Parse(commandParts[2]) - 1;
                    string toSuit = commandParts[3].ToString();
                    move.moveCardToFoundation(from, toSuit);
                }
                else
                {
                    from = int.Parse(commandParts[1]) - 1;
                    to = int.Parse(commandParts[2]) - 1;
                    amount = int.Parse(commandParts[3]);
                    move.moveCardColumn(from, to, amount);
                }
            }
            else if (commandParts[0] == "nextCard")
            {
                stock.NextCard();
            }
            else if (commandParts[0] == "reset")
            {
                stock.ResetWaste();
            }
            else if (commandParts[0] == "exit")
            {
                Debug.Log("Exiting the game (use Application.Quit() in a built version).");
                Application.Quit(); // only works in a built game, not in the editor
            }
            else if (commandParts[0] == "restart")
            {
                Debug.Log("Restarting game...");
                // Reloads the current scene in Unity (safe method)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else if (commandParts[0] == "help")
            {
                Debug.Log(
                    "Available commands:\n" +
                    "mv <column> <target column> <number of cards> - move cards from one column to another\n" +
                    "mv stock <target column> - move card from stock to column\n" +
                    "mv foundation <column> <card suit> - move card to specified foundation\n" +
                    "nextCard - reveal next card from stock\n" +
                    "reset - reset revealed cards from stock\n" +
                    "exit - end game\n" +
                    "restart - restart current scene\n"
                );
            }
            else
            {
                Debug.Log("Invalid command\n");
            }
        }
        catch (IndexOutOfRangeException)
        {
            Debug.Log("Invalid card index\n");
        }
        catch (Exception ex)
        {
            Debug.Log($"An error occurred: {ex.Message}\n");
        }
    }
}
