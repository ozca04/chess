ChessGame game = new ChessGame();
game.PrintBoard();
System.Console.WriteLine("--------------------------------------------------");

while (!game.IsOver)
{
    game.PlayTurn();
}

class ChessGame
{
    public void PlayTurn()
    {
        Console.Write("From: ");
        string from = Console.ReadLine();
        if (from == "q")
        {
            IsOver = true;
            return;
        }
        var (fromRow, fromCol) = ChessGame.letterConverter(from);
        Console.Write("To: ");
        string to = Console.ReadLine();
        var (toRow, toCol) = ChessGame.letterConverter(to);
        MovePiece(fromRow, fromCol, toRow, toCol);
        PrintBoard();
    }

    // char[][] chess_Board =
    // [
    //     ['r', 'n', 'b', 'q', 'k', 'b', 'n', 'r'],
    //     ['p', 'p', 'p', 'p', 'p', 'p', 'p', 'p'],
    //     ['.', '.', '.', '.', '.', '.', '.', '.'],
    //     ['.', '.', '.', '.', '.', '.', '.', '.'],
    //     ['.', '.', '.', '.', '.', '.', '.', '.'],
    //     ['.', '.', '.', '.', '.', '.', '.', '.'],
    //     ['P', 'P', 'P', 'P', 'P', 'P', 'P', 'P'],
    //     ['R', 'N', 'B', 'Q', 'K', 'B', 'N', 'R']
    // ];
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
            Console.Write(8 - row + " ");
            for (int col = 0; col < 8; col++)
            {
                Console.Write(_board[row, col] + " ");

            }
            Console.WriteLine(); //to break the lines, otherwise all 64 squares would end up in one line. 
        }
        Console.WriteLine("  " + "a b c d e f g h ");

    }
    public void MovePiece(int fromRow, int fromColumn, int toRow, int toColumn)
    {
        _board[toRow, toColumn] = _board[fromRow, fromColumn];
        _board[fromRow, fromColumn] = '.';
    }

    public static (int, int) letterConverter(string square)
    {
        return ('8' - square[1], square[0] - 'a');
    }
    public bool IsOver { get; private set; }

}

