using System;
using System.Linq;
using UnityEngine;

/*--class responsible for win condition--*/
public class Win
{
    private Foundation foundation;
    private Column[] columns;
    public bool isWin = false;

    public Win(Foundation Foundation, Column[] Columns)
    {
        foundation = Foundation;
        columns = Columns;
    }

    //checking if the player has won
    public void CheckWin()
    {
        if (foundation.IsComplete() && columns.All(c => c.IsEmpty()))
        {
            isWin = true;
            Debug.Log(">>>>> 🎉 You Won! 🎉 <<<<<");
        }
    }
}
