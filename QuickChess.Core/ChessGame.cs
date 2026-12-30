public class ChessGame
{
    //Board
    private char[,] _board =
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

    //All the legal moves. 
    public List<(int, int, int, int)> GetLegalMoves()
    {
        List<(int, int, int, int)> moves = new List<(int, int, int, int)>();

        for (int fromRow = 0; fromRow < 8; fromRow++)
        {
            for (int fromCol = 0; fromCol < 8; fromCol++)
            {
                if (!IsOwnPiece(fromRow, fromCol)) continue;

                for (int toRow = 0; toRow < 8; toRow++)
                {
                    for (int toCol = 0; toCol < 8; toCol++)
                    {
                        if (IsLegalMove(fromRow, fromCol, toRow, toCol) && !IsOwnPiece(toRow, toCol))
                        {
                            moves.Add((fromRow, fromCol, toRow, toCol));
                        }
                    }
                }
            }
        }
        return moves;
    }

    public MoveResult MakeMove(int fromRow, int fromCol, int toRow, int toCol)
    {
        if (IsOver) return MoveResult.GameOver;
        //check the move, and make the play.
        if (!IsLegalMove(fromRow, fromCol, toRow, toCol)) return MoveResult.IllegalMove;
        if (IsOwnPiece(toRow, toCol)) return MoveResult.OwnPiece;
        ApplyMove(fromRow, fromCol, toRow, toCol);
        return MoveResult.MoveMade;
    }

    //Makes the move silently, no printing and no checks.
    public char ApplyMove(int fromRow, int fromCol, int toRow, int toCol)
    {
        char takenPiece = _board[toRow, toCol];
        if (IsGameOver(toRow, toCol))
        {
            IsOver = true;
        }
        MovePiece(fromRow, fromCol, toRow, toCol);
        WhitesMove = !WhitesMove;
        return takenPiece;
    }
    public void UndoMove(int fromRow, int fromCol, int toRow, int toCol, char takenPiece)
    {
        MovePiece(toRow, toCol, fromRow, fromCol);
        _board[toRow, toCol] = takenPiece;
        WhitesMove = !WhitesMove;
        IsOver = false;
    }

    //is the piece on this square mine?
    public bool IsOwnPiece(int row, int col)
    {
        char piece = _board[row, col];
        if (WhitesMove) return char.IsUpper(piece);
        return char.IsLower(piece);
    }

    private bool IsGameOver(int toRow, int toCol)
    {
        char to = _board[toRow, toCol];
        if (to == 'k' || to == 'K')
        {
            return true;
        }
        return false;
    }

    //How pieces move. 
    private bool IsLegalMove(int fromRow, int fromCol, int toRow, int toCol)
    {
        int rows = Math.Abs(toRow - fromRow);
        int cols = Math.Abs(toCol - fromCol);
        char piece = _board[fromRow, fromCol];
        bool straightLine = (rows == 0 || cols == 0) && rows + cols > 0;
        bool diagonalLine = (rows == cols) && rows > 0;
        //Knight movement.
        if (piece == 'n' || piece == 'N')
        {
            if ((rows == 2 && cols == 1) || (rows == 1 && cols == 2))
            {
                return true;
            }
            return false;
        }
        //King movement. 
        if (piece == 'k' || piece == 'K')
        {
            if ((rows == 1 && cols == 1) || (rows == 0 && cols == 1) || (rows == 1 && cols == 0))
            {
                return true;
            }
            return false;
        }
        //Rook movement.
        if (piece == 'r' || piece == 'R')
        {
            if (straightLine && IsPathClear(fromRow, fromCol, toRow, toCol))
            {
                return true;
            }
            return false;
        }
        //Bishop movement. 
        if (piece == 'b' || piece == 'B')
        {
            if (diagonalLine && IsPathClear(fromRow, fromCol, toRow, toCol))
            {
                return true;
            }
            return false;
        }
        //Queen movement.
        if (piece == 'q' || piece == 'Q')
        {
            if ((straightLine || diagonalLine) && IsPathClear(fromRow, fromCol, toRow, toCol))
            {
                return true;
            }
            return false;
        }
        //Pawn movement.
        if (piece == 'p' || piece == 'P')
        {
            int direction = char.IsUpper(piece) ? -1 : 1;
            int startRow = char.IsUpper(piece) ? 6 : 1;
            int rowDiff = toRow - fromRow;
            char target = _board[toRow, toCol];

            //One step forward.
            if (cols == 0 && rowDiff == direction && target == '.')
            {
                return true;
            }
            //Two steps forward from the start.
            if (cols == 0 && fromRow == startRow && rowDiff == 2 * direction && target == '.' && _board[fromRow + direction, fromCol] == '.')
            {
                return true;
            }
            //Diagonal capture.
            if (cols == 1 && rowDiff == direction && target != '.')
            {
                return true;
            }
            return false;
        }
        return true;
    }


    //Check if the path clear for, Queen, Bishop and Rook. 
    private bool IsPathClear(int fromRow, int fromCol, int toRow, int toCol)
    {
        int rowStep = Math.Sign(toRow - fromRow);
        int colStep = Math.Sign(toCol - fromCol);

        int row = fromRow + rowStep;                // start one square AFTER the piece
        int col = fromCol + colStep;

        while (row != toRow || col != toCol)        // stop when we reach the target
        {
            if (_board[row, col] != '.') return false;   // something is in the way
            row += rowStep;                         // take one more step
            col += colStep;
        }
        return true;
    }


    // Move tracker. 
    public bool WhitesMove { get; private set; } = true;

    //What actually makes the piece move. 
    private void MovePiece(int fromRow, int fromColumn, int toRow, int toColumn)
    {
        _board[toRow, toColumn] = _board[fromRow, fromColumn];
        _board[fromRow, fromColumn] = '.';
    }
    //To convert numbers back to a square, like "e4"
    public static string SquareName(int row, int col)
    {
        return (char)('a' + col) + (8 - row).ToString();
    }


    // End conditions. 
    public bool IsOver { get; private set; }

    public char GetPiece(int row, int col)
    {
        return _board[row, col];
    }

}
