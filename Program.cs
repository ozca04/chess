ChessGame game = new ChessGame();
Engine engine = new Engine();
game.PrintBoard();
System.Console.WriteLine("--------------------------------------------------");

while (!game.IsOver)
{
    if (game.GetLegalMoves().Count == 0)
    {
        System.Console.WriteLine("Draw!");
        break;
    }
    if (game.whitesMove)
    {
        game.PlayTurn();
    }
    else
    {
        var (fromRow, fromCol, toRow, toCol) = engine.PickMove(game);
        Console.WriteLine("Engine played: " + ChessGame.SquareName(fromRow, fromCol) + " -> " + ChessGame.SquareName(toRow, toCol));
        game.MakeMove(fromRow, fromCol, toRow, toCol);

    }
}


