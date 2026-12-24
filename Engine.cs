class Engine
{
    private Random _random = new Random();
    //Pieces values.
    private int GetPieceValue(char piece)
    {
        return char.ToLower(piece) switch
        {
            'p' => 1,
            'n' => 3,
            'b' => 3,
            'r' => 5,
            'q' => 9,
            'k' => 10000,
            _ => 0
        };
    }

    //Random move picer. 
    public (int, int, int, int) PickMove(ChessGame game)
    {
        int bestValue = 0;
        (int, int, int, int) bestMove = (0, 0, 0, 0);
        List<(int, int, int, int)> legalMoves = game.GetLegalMoves();
        foreach (var (fromRow, fromCol, toRow, toCol) in legalMoves)
        {
            int value = GetPieceValue(game.GetPiece(toRow, toCol));
            if (value > bestValue)
            {
                bestValue = value;
                bestMove = (fromRow, fromCol, toRow, toCol);
            }
        }
        if (bestValue == 0)
        {
            int n = _random.Next(legalMoves.Count);
            return legalMoves[n];
        }
        return bestMove;
    }
}