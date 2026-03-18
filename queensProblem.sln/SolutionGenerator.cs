namespace _8_queens;

public static class SolutionGenerator
{
    private static Board boardObject;
    private static  int Counter { get; set; }
    private static int ColumnIndex { get; set; }
    private static bool OutOfSolutions { get; set; }
    private static bool NoSolutionsLeft()
    {
        for (int i = 0; i < boardObject.Board_.Length; i++)
        {
            if (boardObject.Board_[0][i] != "@")
            {
                return false;
            }
        }
        return true;
    }

    private static void CheckRow()
    {
        if (ColumnIndex == boardObject.Board_.Length && NoSolutionsLeft() == false)
        {
            Counter++;
            Console.WriteLine($"found solution {Counter}");
            Console.WriteLine();
            boardObject.PrintBoard();
            ColumnIndex--;
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            return;
        }
        
        for (int i = 0; i < boardObject.Board_.GetLength(0); i++)
        {
            if (boardObject.Board_[ColumnIndex][i] == "-")
            {
                boardObject.PlaceQueen(ColumnIndex, i);
                ColumnIndex++;
                return;
            }
        }

        if (ColumnIndex == 0)
        {
            OutOfSolutions = true;
            return;
        }
        
        for (int i = 0; i < boardObject.Board_.Length; i++)
        {
            if (boardObject.Board_[ColumnIndex - 1][i] == "8")
            {
                boardObject.ExcludeQueen(ColumnIndex - 1, i);
            }
            if (boardObject.Board_[ColumnIndex][i] == "@")
            {
                boardObject.Board_[ColumnIndex][i] = "-";
            }
        }
        ColumnIndex--;
    }

    public static void GenerateSolutions(Board borad)
    {
        boardObject = borad;
        while (OutOfSolutions == false)
        {
            CheckRow();
        }
    }
}
