public class Engine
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

    //Picks the best move for black. If several are equally good, picks one of them at random.
    public (int, int, int, int) PickMove(ChessGame game)
    {
        int bestScore = 100000;
        List<(int, int, int, int)> bestMoves = new List<(int, int, int, int)>();
        List<(int, int, int, int)> legalMoves = game.GetLegalMoves();
        foreach (var (fromRow, fromCol, toRow, toCol) in legalMoves)
        {
            char takenPiece = game.ApplyMove(fromRow, fromCol, toRow, toCol);
            int score = Search(game, 4, int.MinValue, bestScore + 1);
            game.UndoMove(fromRow, fromCol, toRow, toCol, takenPiece);
            if (score < bestScore)
            {
                bestScore = score;
                bestMoves.Clear();
                bestMoves.Add((fromRow, fromCol, toRow, toCol));
            }
            else if (score == bestScore)
            {
                bestMoves.Add((fromRow, fromCol, toRow, toCol));
            }
        }
        //All of these are equally good, so pick any.
        int n = _random.Next(bestMoves.Count);
        return bestMoves[n];
    }
    //Who's winning? Adds up white's pieces and subtracts black's, so above 0 white winning.
    public int Evaluate(ChessGame game)
    {
        char piece = '.';
        int value = 0;
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                piece = game.GetPiece(row, col);
                if (char.IsUpper(piece)) value += GetPieceValue(piece);
                else value -= GetPieceValue(piece);
            }

        }
        return value;
    }
    private int Search(ChessGame game, int depth, int alpha, int beta)
    {
        if (game.IsOver || depth == 0) return Evaluate(game);
        List<(int, int, int, int)> legalMoves = game.GetLegalMoves();
        if (legalMoves.Count == 0) return 0;
        int best = game.WhitesMove ? int.MinValue : int.MaxValue;
        foreach (var (fromRow, fromCol, toRow, toCol) in legalMoves)
        {
            char takenPiece = game.ApplyMove(fromRow, fromCol, toRow, toCol);
            int score = Search(game, depth - 1, alpha, beta);
            game.UndoMove(fromRow, fromCol, toRow, toCol, takenPiece);
            if (game.WhitesMove)
            {
                if (score > best) best = score;
                if (best > alpha) alpha = best;
            }
            else
            {
                if (score < best) best = score;
                if (best < beta) beta = best;
            }
            if (beta <= alpha) break;
        }
        return best;
    }
}