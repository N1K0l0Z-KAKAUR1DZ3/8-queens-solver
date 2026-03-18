
using System.IO.Compression;

namespace _8_queens;

internal class Program
{
    static void Main()
    {
        int dimentions = 8;
        Board board = new Board(dimentions);
        SolutionGenerator.GenerateSolutions(board);
    }

}

