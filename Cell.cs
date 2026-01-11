using System;

// Represents a single cell in the grid
public class Cell
{
    public bool IsRevealed { get; set; }
    public bool IsFlagged { get; set; }
    public bool IsMine { get; set; }
    public int AdjacentMines { get; set; }

    public Cell() { } // Parameterless constructor needed for serialization
}