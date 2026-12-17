ChessGame game = new ChessGame();
game.PrintBoard();
game.MovePiece(6, 4, 4, 4);
System.Console.WriteLine("--------------------------------------------------");
game.PrintBoard();

class ChessGame
{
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
}

