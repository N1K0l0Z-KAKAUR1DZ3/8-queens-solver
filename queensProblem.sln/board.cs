using System.Net.Http.Headers;

namespace _8_queens;

public class Board
{
    public string[][] Board_ { get; private set; }

    public Board(int dimentions)
    {   
        Board_ = CreateBoard(dimentions);
    }
    public void PlaceQueen(int i, int j)
    {
        int horisontalOffset = 1;
        Board_[i][j] = "8";
        for (int columnIndex = i + 1; columnIndex < Board_.GetLength(0); columnIndex++)
        {
            Board_[columnIndex][j] = AttackStack(Board_[columnIndex][j]);
            if (j - horisontalOffset >= 0)
            {
                Board_[columnIndex][j - horisontalOffset] = AttackStack(Board_[columnIndex][j - horisontalOffset]);
            }

            if (j + horisontalOffset <= Board_.GetLength(0) - 1)
            {
                Board_[columnIndex][j + horisontalOffset] = AttackStack(Board_[columnIndex][j + horisontalOffset]);
            }
            horisontalOffset++;
        }
    }
    public void ExcludeQueen(int i, int j)
    {
        int horisontalOffset = 1;
        Board_[i][j] = "@";
        for (int columnIndex = i + 1; columnIndex < Board_.Length; columnIndex++)
        {
            Board_[columnIndex][j] = RemoveAttackStack(Board_[columnIndex][j]);
            if (j - horisontalOffset >= 0)
            {
                Board_[columnIndex][j - horisontalOffset] = RemoveAttackStack(Board_[columnIndex][j - horisontalOffset]);

            }

            if (j + horisontalOffset <= Board_.Length - 1)
            {
                Board_[columnIndex][j + horisontalOffset] = RemoveAttackStack(Board_[columnIndex][j + horisontalOffset]);
            }

            horisontalOffset++;
        }
    }
    private string RemoveAttackStack(string character)
    {
        if (character == "=")
        {
            return "X";
        }
        if (character == "X")
        {
            return "#";
        }
        return "-";
    }
    private string AttackStack(string character)
    {
        if (character == "#")
        {
            return "X";
        }
        if (character == "X")
        {
            return "=";
        }
        return "#";
    }
    public void PrintBoard()
    {
        string[][] result = MakeCopy();
        FilterBoard(result);

        for (int i = 0; i < result.GetLength(0); i++)
        {
            for (int j = 0; j < result.GetLength(0); j++)
            {
                Console.Write($"{result[i][j]} ");
            }
            Console.WriteLine();
        }
    }
    private string[][] FilterBoard(string[][] board)
    {
        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(0); j++)
            {
                if (board[i][j] == "8")
                {
                    continue;
                }
                board[i][j] = "-";
            }
        }
        return board;
    }
    public string[][] CreateBoard(int dimentions)
    {
        Board_ = new string[dimentions][];
        for (int i = 0; i < dimentions; i++)
        {
            Board_[i] = new string[dimentions];
            for (int j = 0; j < dimentions; j++)
            {
                Board_[i][j] = "-";
            }
        }

        return Board_;
    }
    private string[][] MakeCopy()
    {
        string[][] copy = new string[Board_.Length][];
        for (int i = 0; i < Board_.Length; i++)
        {
            copy[i] = new string[Board_.GetLength(0)];
            for (int j = 0; j < Board_.GetLength(0); j++)
            {
                copy[i][j] = Board_[i][j];
            }
        }
        return copy;
    }
}



