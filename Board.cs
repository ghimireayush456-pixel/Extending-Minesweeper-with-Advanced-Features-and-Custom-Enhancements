using System;
using System.Collections.Generic;

// Represents the game board
public class Board
{
    public int Rows { get; set; }
    public int Columns { get; set; }
    public List<Cell> Cells { get; set; }
    public int RemainingMines { get; set; }
    public TimeSpan ElapsedTime { get; set; }
    public int Points { get; set; }

    public Board() { } // Parameterless constructor for serialization

    public Board(int rows, int columns, int mines)
    {
        Rows = rows;
        Columns = columns;
        RemainingMines = mines;
        Cells = new List<Cell>();
        // Initialize cells
        for (int i = 0; i < Rows * Columns; i++)
            Cells.Add(new Cell());
        // Place mines randomly
        var rnd = new Random();
        int minesPlaced = 0;
        while (minesPlaced < mines)
        {
            int index = rnd.Next(Cells.Count);
            if (!Cells[index].IsMine)
            {
                Cells[index].IsMine = true;
                minesPlaced++;
            }
        }
        CalculateAdjacentMines();
    }

    private void CalculateAdjacentMines()
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                int index = r * Columns + c;
                int count = 0;
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int nr = r + dr;
                        int nc = c + dc;
                        if (nr >= 0 && nr < Rows && nc >= 0 && nc < Columns)
                        {
                            int neighborIndex = nr * Columns + nc;
                            if (Cells[neighborIndex].IsMine)
                                count++;
                        }
                    }
                }
                Cells[index].AdjacentMines = count;
            }
        }
    }
}