using ConsoleSnakeGame;
Console.CursorVisible = false;
bool playAgain = true;
while(playAgain)
{
    Console.Clear();
    var engine = new GameEngine(40, 20);
    var renderer = new ConsoleRenderer(engine);
    renderer.DrawBorder();
    bool isPaused = false;

    while (!engine.IsGameOver)
    {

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
                    if (isPaused)
                        engine.IsGameOver = true;
                    break;
                case ConsoleKey.P:
                    if (!isPaused)
                    {
                        isPaused = true;
                    }
                    else
                    {
                        isPaused = false;
                    }
                    break;


            }

        }

        //// Шаг игровой логики
        //engine.Update();

        //// Отрисовка изменений на экране
        //renderer.Render();

        //Пауза между тиками 
        // потом как я понимаю нужно будет доработка
        // чтобы было ускорение по мере роста счёта
        if (!isPaused)
        {
            engine.Update();
            renderer.Render();
            Thread.Sleep(Math.Max(60, 150 - (engine.Score / 10) * 4));
        }
        else
        {
            Thread.Sleep(50);
        }

    }

    Console.SetCursorPosition(0, engine.Height + 1);
    Console.WriteLine($"Game Over! Score : {engine.Score}");
    Console.WriteLine("Press R to Restart or Q to Quit");
    string content = File.ReadAllText(engine.path);
    int resulter;
    int.TryParse(content, out resulter);
    if (content == "" || resulter < engine.Score)
    {
        File.WriteAllText(engine.path, engine.Score.ToString());
    }
    while (Console.KeyAvailable)
        Console.ReadKey(true);
    renderer.DrawGameOverGlitch(startX: 4, startY: 4);
    while (true)
    {
        var key = Console.ReadKey(true).Key;
        if (key == ConsoleKey.R)
        {
            break;
        }
        else if (key == ConsoleKey.Q)
        {
            playAgain = false;
            break;
        }
    }
}

Console.CursorVisible = true;