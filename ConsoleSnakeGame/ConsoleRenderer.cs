using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace ConsoleSnakeGame
{
    internal class ConsoleRenderer
    {
        private readonly GameEngine _engine;
        private Point? _lastSuperFood;
        public void DrawBorder()
        {
            for (int i = 0; i < _engine.Width; i++)
            {
                Console.SetCursorPosition(i, 0);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write('#');

                Console.SetCursorPosition(i, _engine.Height - 1);
                Console.Write('#');
            }
            for (int y = 0; y < _engine.Height; y++)
            {
                Console.SetCursorPosition(0, y);
                Console.Write('#');

                Console.SetCursorPosition(_engine.Width - 1, y);
                Console.Write('#');
            }
        }
        public void Render()
        {
            if (_engine.snake.LastTail is Point tail)
            {
                Console.SetCursorPosition(tail.X, tail.Y);
                Console.Write(' ');
            }
            foreach (var x in _engine.snake.points)
            {
                Console.SetCursorPosition(x.X , x.Y);
                Console.Write("o");
                
            }
            Console.SetCursorPosition(_engine.snake.Head.X, _engine.snake.Head.Y);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write('@');
            Console.ResetColor();

            Console.SetCursorPosition(_engine.Food.X , _engine.Food.Y);
            Console.Write("*");
            if (_lastSuperFood != _engine.SuperFood)
            {
                if (_lastSuperFood != null)
                {
                    Console.SetCursorPosition(_lastSuperFood.X, _lastSuperFood.Y);
                    Console.Write(" ");
                }
                if (_engine.SuperFood != null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.SetCursorPosition(_engine.SuperFood.X, _engine.SuperFood.Y);
                    Console.Write("$");
                    Console.ResetColor();
                }
                _lastSuperFood = _engine.SuperFood;
            }


            Console.SetCursorPosition(0, _engine.Height);
            _engine.BestScore = File.ReadAllText(_engine.path);
            if (_engine.BestScore == null || _engine.BestScore == "")
            {
                _engine.BestScore = "No record";
            }
            Console.WriteLine($"Score: {_engine.Score}   \tRecord : {_engine.BestScore}");
            // не забыть по приколу ассинхронно запустить I + 10
        }
        public ConsoleRenderer(GameEngine engine) 
        {
            _engine = engine;
        }
        public void DrawGameOverGlitch(int startX, int startY)
        {
            string[] gameLines =
            {
        " #####   #####  #######   ##### ",
        "##   ##      ## ## # ##  ##   ##",
        "##   ##  ###### ## # ##  #######",
        " ###### ##   ## ## # ##  ##     ",
        "     ## ##   ## ##   ##  ##     ",
        " #####   ###### ##   ##   ##### "
    };

            string[] overLines =
            {
        " #####  ##   ##  #####   ##### ",
        "##   ## ##   ## ##   ## ##   ##",
        "##   ## ##   ## ####### ##     ",
        "##   ##  ## ##  ##      ##     ",
        " #####    ###    #####  ##     "
    };

            // Вспомогательная функция: рисует только символы '#', не затирая пробелы
            void DrawLayer(string[] lines, int x, int y, ConsoleColor color)
            {
                Console.ForegroundColor = color;
                for (int row = 0; row < lines.Length; row++)
                {
                    for (int col = 0; col < lines[row].Length; col++)
                    {
                        if (lines[row][col] == '#')
                        {
                            Console.SetCursorPosition(x + col, y + row);
                            Console.Write('█');
                        }
                    }
                }
            }

            // 1. Голубой сдвиг влево
            DrawLayer(gameLines, startX - 1, startY, ConsoleColor.Cyan);
            DrawLayer(overLines, startX - 1, startY + 7, ConsoleColor.Cyan);

            // 2. Красный сдвиг вправо
            DrawLayer(gameLines, startX + 1, startY, ConsoleColor.Red);
            DrawLayer(overLines, startX + 1, startY + 7, ConsoleColor.Red);

            // 3. Основной текст поверх (белый, чтобы было видно на чёрном фоне)
            DrawLayer(gameLines, startX, startY, ConsoleColor.White);
            DrawLayer(overLines, startX, startY + 7, ConsoleColor.White);

            Console.ResetColor();
        }
    }
}
