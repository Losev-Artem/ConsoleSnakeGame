using ConsoleSnakeGame;

GameEngine engine = new GameEngine(40, 20);
while (!engine.IsGameOver)
{
    // 1. Обработка всех нажатий, накопившихся за тик
    while (Console.KeyAvailable)
    {

            var key = Console.ReadKey(true).Key; // true — чтобы символ клавиши не печатался в консоль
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
            

        }

    }

    // 2. Шаг игровой логики
    engine.Update();

    // 3. Отрисовка изменений на экране
    //renderer.Render();

    // 4. Пауза между тиками (скорость игры)
    Thread.Sleep(150);
}
