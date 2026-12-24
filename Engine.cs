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
        List<(int, int, int, int)> legalMoves = game.GetLegalMoves();
        int n = _random.Next(legalMoves.Count);
        return legalMoves[n];
    }
}