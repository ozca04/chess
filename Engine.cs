class Engine
{
    Random _random = new Random();

    public (int, int, int, int) PickMove(ChessGame game)
    {
        List<(int, int, int, int)> legalMoves = game.GetLegalMoves();
        int n = _random.Next(legalMoves.Count);
        return legalMoves[n];
    }
}