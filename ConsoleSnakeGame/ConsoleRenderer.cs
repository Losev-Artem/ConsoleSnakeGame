using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSnakeGame
{
    internal class ConsoleRenderer
    {
        private readonly GameEngine _engine;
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

            Console.SetCursorPosition(0, _engine.Height);
            Console.WriteLine($"Score: {_engine.Score}   ");
        }
        public ConsoleRenderer(GameEngine engine) 
        {
            _engine = engine;
        }
    }
}
