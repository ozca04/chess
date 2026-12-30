ChessGame game = new ChessGame();
Engine engine = new Engine();
ConsoleUI.PrintBoard(game);
System.Console.WriteLine("--------------------------------------------------");

while (!game.IsOver)
{
    if (game.GetLegalMoves().Count == 0)
    {
        System.Console.WriteLine("Draw!");
        break;
    }
    if (game.WhitesMove)
    {
        if (!ConsoleUI.PlayTurn(game)) break; //the player quit
    }
    else
    {
        var (fromRow, fromCol, toRow, toCol) = engine.PickMove(game);
        Console.WriteLine("Engine played: " + ChessGame.SquareName(fromRow, fromCol) + " -> " + ChessGame.SquareName(toRow, toCol));
        game.MakeMove(fromRow, fromCol, toRow, toCol);
        ConsoleUI.PrintBoard(game);

    }
}
if (game.IsOver) Console.WriteLine(game.WhitesMove ? "Black won!" : "White won!");

