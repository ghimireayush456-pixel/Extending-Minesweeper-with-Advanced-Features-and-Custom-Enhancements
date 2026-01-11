using System;
using System.Collections.Generic;
using System.Windows.Forms;

// Handles core game actions
public class GameLogic
{
    private Board board;
    private List<Button> buttons;
    public bool IsGameOver { get; private set; }
    public bool IsWin { get; private set; }

    public GameLogic(Board gameBoard, List<Button> uiButtons)
    {
        this.board = gameBoard;
        this.buttons = uiButtons;
        IsGameOver = false;
        IsWin = false;
    }

    public void RevealCell(int index)
    {
        if (index < 0 || index >= board.Cells.Count || IsGameOver)
            return;

        var cell = board.Cells[index];

        if (cell.IsRevealed || cell.IsFlagged)
            return;

        cell.IsRevealed = true;
        UpdateButton(index);

        if (cell.IsMine)
        {
            // Player hit a mine
            IsGameOver = true;
            RevealAllMines();
            MessageBox.Show("Game Over! You hit a mine.");
            return;
        }

        if (cell.AdjacentMines == 0)
        {
            // Reveal neighbors recursively
            foreach (int neighbor in GetNeighbors(index))
            {
                if (!board.Cells[neighbor].IsRevealed)
                    RevealCell(neighbor);
            }
        }

        CheckWin();
    }

    public void ToggleFlag(int index)
    {
        if (index < 0 || index >= board.Cells.Count || board.Cells[index].IsRevealed || IsGameOver)
            return;

        var cell = board.Cells[index];
        cell.IsFlagged = !cell.IsFlagged;
        UpdateButton(index);
    }

    private void CheckWin()
    {
        foreach (var cell in board.Cells)
        {
            if (!cell.IsMine && !cell.IsRevealed)
                return;
        }
        IsWin = true;
        IsGameOver = true;
        MessageBox.Show("Congratulations! You won!");
    }

    private void RevealAllMines()
    {
        for (int i = 0; i < board.Cells.Count; i++)
        {
            if (board.Cells[i].IsMine)
            {
                board.Cells[i].IsRevealed = true;
                UpdateButton(i);
            }
        }
    }

    private IEnumerable<int> GetNeighbors(int index)
    {
        int row = index / board.Columns;
        int col = index % board.Columns;
        for (int dr = -1; dr <= 1; dr++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0) continue;
                int nr = row + dr;
                int nc = col + dc;
                if (nr >= 0 && nr < board.Rows && nc >= 0 && nc < board.Columns)
                {
                    yield return nr * board.Columns + nc;
                }
            }
        }
    }

    private void UpdateButton(int index)
    {
        var btn = buttons[index];
        var cell = board.Cells[index];

        if (cell.IsRevealed)
        {
            btn.Enabled = false;
            if (cell.IsMine)
                btn.Text = "💣";
            else if (cell.AdjacentMines > 0)
                btn.Text = cell.AdjacentMines.ToString();
            else
                btn.Text = "";
        }
        else
        {
            btn.Text = cell.IsFlagged ? "🚩" : "";
        }
    }
}