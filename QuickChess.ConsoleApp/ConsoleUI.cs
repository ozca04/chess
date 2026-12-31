static class ConsoleUI
{
    public static void PrintBoard(ChessGame game)
    {
        for (int row = 0; row < 8; row++)
        {
            Console.Write(8 - row + "|" + " ");
            for (int col = 0; col < 8; col++)
            {
                Console.Write(game.GetPiece(row, col) + " ");

            }
            Console.WriteLine(); //to break the lines, otherwise all 64 squares would end up in one line. 
        }
        Console.WriteLine("   " + "---------------");
        Console.WriteLine("   " + "a b c d e f g h ");

    }

    //Asks the player for a move. Returns false if the player quits.
    public static bool PlayTurn(ChessGame game)
    {
        int fromRow, fromCol;
        if (game.WhitesMove) Console.WriteLine("White to move ");
        else Console.WriteLine("Black to move ");
        Console.Write("From: ");
        string? from = Console.ReadLine();

        //if we dont put null here, a bad input loops the "from: "
        if (from == "q" || from == null) return false;
        if (IsValidSquare(from) == false)
        {
            Console.WriteLine("Bad input!");
            return true;
        }
        (fromRow, fromCol) = LetterConverter(from);
        //is it my piece?
        if (!game.IsOwnPiece(fromRow, fromCol))
        {
            Console.WriteLine("That's not your piece!");
            return true;
        }

        int toRow, toCol;
        Console.Write("To: ");
        string? to = Console.ReadLine();
        if (to == "q" || to == null) return false;
        if (IsValidSquare(to) == false)
        {
            Console.WriteLine("Bad input!");
            return true;
        }
        (toRow, toCol) = LetterConverter(to);
        var result = game.MakeMove(fromRow, fromCol, toRow, toCol);
        if (result == MoveResult.IllegalMove) Console.WriteLine("Illegal Move!");
        else if (result == MoveResult.OwnPiece) Console.WriteLine("You Cannot Take Your Own Piece!");
        else if (result == MoveResult.GameOver) Console.WriteLine("Game Over");
        else if (result == MoveResult.MoveMade) PrintBoard(game);
        return true;
    }

    //Is the typed text a square, like "e4"?
    private static bool IsValidSquare(string input)
    {
        char[] letters = ['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h'];
        return input.Length == 2 && letters.Contains(input[0]) && '0' < input[1] && input[1] < '9';
    }

    //To convert letter to usable numbers 
    private static (int, int) LetterConverter(string square)
    {
        return ('8' - square[1], square[0] - 'a');
    }
}
