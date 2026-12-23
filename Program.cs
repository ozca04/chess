ChessGame game = new ChessGame();
game.PrintBoard();
Console.WriteLine(game.GetLegalMoves().Count);
System.Console.WriteLine("--------------------------------------------------");

while (!game.IsOver)
{
    game.PlayTurn();
}


