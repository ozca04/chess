ChessGame game = new ChessGame();
game.PrintBoard();
System.Console.WriteLine("--------------------------------------------------");

while (!game.IsOver)
{
    game.PlayTurn();
}

class ChessGame
{
    //Board
    char[,] _board =
    {
        {'r', 'n', 'b', 'q', 'k', 'b', 'n', 'r'},
        {'p', 'p', 'p', 'p', 'p', 'p', 'p', 'p'},
        {'.', '.', '.', '.', '.', '.', '.', '.'},
        {'.', '.', '.', '.', '.', '.', '.', '.'},
        {'.', '.', '.', '.', '.', '.', '.', '.'},
        {'.', '.', '.', '.', '.', '.', '.', '.'},
        {'P', 'P', 'P', 'P', 'P', 'P', 'P', 'P'},
        {'R', 'N', 'B', 'Q', 'K', 'B', 'N', 'R'},
    };
    public void PrintBoard()
    {
        for (int row = 0; row < 8; row++)
        {
            Console.Write(8 - row + "|" + " ");
            for (int col = 0; col < 8; col++)
            {
                Console.Write(_board[row, col] + " ");

            }
            Console.WriteLine(); //to break the lines, otherwise all 64 squares would end up in one line. 
        }
        Console.WriteLine("   " + "---------------");
        Console.WriteLine("   " + "a b c d e f g h ");

    }
    //Moves
    private bool InputChecker4Moves(string input)
    {
        char[] letters = ['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h'];
        return input.Length == 2 && letters.Contains(input[0]) && '0' < input[1] && input[1] < '9';
    }

    public void PlayTurn()
    {
        int fromRow, fromCol;
        if (whitesMove) Console.WriteLine("White to move ");
        else Console.WriteLine("Black to move ");
        Console.Write("From: ");
        string from = Console.ReadLine();
        if (from == "q")
        {
            IsOver = true;
            return;
        }
        if (InputChecker4Moves(from) == false)
        {
            Console.WriteLine("Bad input!");
            return;
        }
        (fromRow, fromCol) = LetterConverter(from);

        int toRow, toCol;
        Console.Write("To: ");
        string to = Console.ReadLine();
        if (InputChecker4Moves(to) == false)
        {
            Console.WriteLine("Bad input!");
            return;
        }
        (toRow, toCol) = LetterConverter(to);
        //check the turns, and make the play.
        if (!IsLegalMove(fromRow, fromCol, toRow, toCol))
        {
            Console.WriteLine("Illegal move!");
            return;
        }
        if (IsOwnPiece(toRow, toCol))
        {
            Console.WriteLine("You can't capture your own piece!");
            return;
        }
        if (whitesMove == true)
        {

            if (char.IsUpper(_board[fromRow, fromCol]))
            {
                MovePiece(fromRow, fromCol, toRow, toCol);
                whitesMove = !whitesMove;
            }
            else
            {
                Console.WriteLine("That's not your piece. White to move.");
                return;
            }
        }
        else
        {
            if (char.IsLower(_board[fromRow, fromCol]))
            {
                MovePiece(fromRow, fromCol, toRow, toCol);
                whitesMove = !whitesMove;
            }
            else
            {
                Console.WriteLine("That's not your piece. Black to move.");
                return;
            }
        }
        PrintBoard();
    }
    //can take own piece?
    private bool IsOwnPiece(int row, int col)
    {
        char piece = _board[row, col];
        if (whitesMove) return char.IsUpper(piece);
        return char.IsLower(piece);
    }
    //knight movement 
    private bool IsLegalMove(int fromRow, int fromCol, int toRow, int toCol)
    {
        int rows = Math.Abs(toRow - fromRow);
        int cols = Math.Abs(toCol - fromCol);
        char piece = _board[fromRow, fromCol];
        //knight movement.
        if (piece == 'n' || piece == 'N')
        {
            if ((rows == 2 && cols == 1) || (rows == 1 && cols == 2))
            {
                return true;
            }
            return false;
        }
        if (piece == 'k' || piece == 'K')
        {
            if ((rows == 1 && cols == 1) || (rows == 0 && cols == 1) || (rows == 1 && cols == 0))
            {
                return true;
            }
            return false;
        }
        return true;
    }

    // Move tracker. 
    public bool whitesMove { get; private set; } = true;
    //
    private void MovePiece(int fromRow, int fromColumn, int toRow, int toColumn)
    {
        _board[toRow, toColumn] = _board[fromRow, fromColumn];
        _board[fromRow, fromColumn] = '.';
    }
    private static (int, int) LetterConverter(string square)
    {
        return ('8' - square[1], square[0] - 'a');
    }


    // End conditions. 
    public bool IsOver { get; private set; }

}

