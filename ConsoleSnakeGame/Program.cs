using ConsoleSnakeGame;

var engine = new GameEngine(40, 20);
var renderer = new ConsoleRenderer(engine);
renderer.DrawBorder();

while (!engine.IsGameOver)
{
    Console.CursorVisible = false;

    while (Console.KeyAvailable)
    {

            var key = Console.ReadKey(true).Key; 
            switch (key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                    engine.snake.ChangeDirecion(Direction.Up);
                    break;
                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    engine.snake.ChangeDirecion(Direction.Down);
                    break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.A:
                    engine.snake.ChangeDirecion(Direction.Left);
                    break;
                case ConsoleKey.RightArrow:
                case ConsoleKey.D:
                    engine.snake.ChangeDirecion(Direction.Right);
                    break;
                case ConsoleKey.Q:
                return;

        }

    }

    // Шаг игровой логики
    engine.Update();

    // Отрисовка изменений на экране
    renderer.Render();

    //Пауза между тиками 
    // потом как я понимаю нужно будет доработка
    // чтобы было ускорение по мере роста счёта
    Thread.Sleep(150);
}
Console.SetCursorPosition(0, engine.Height + 1);
Console.WriteLine($"Game Over! Score : {engine.Score}");
string content = File.ReadAllText(engine.path);
int resulter;
int.TryParse(content, out resulter);
if (content == "" || resulter < engine.Score)
{
    File.WriteAllText(engine.path, engine.Score.ToString());
}

Console.CursorVisible = true;


