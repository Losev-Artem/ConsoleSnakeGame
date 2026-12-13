using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSnakeGame
{
    internal class GameEngine
    {
        private readonly Random _random = new();
        public Snake snake { get; private set; }
        public Point Food { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public bool IsGameOver { get; private set; }
        public GameEngine(int width , int height) 
        {
            Width = width;
            Height = height;
            Point startpoint = new Point(width / 2, height / 2);
            snake = new Snake(startpoint, Direction.Right);
        }
        private void SpawnFood()
        {
            Point candidate;
            do
            {
                int x = _random.Next(1, Width - 1);
                int y = _random.Next(1, Height - 1);
                candidate = new Point(x, y);
            }
            while (snake.points.Contains(candidate)); // или Snake.Body.Contains(candidate)

            Food = candidate;
        }

        public void Update()
        {
            //if (IsGameOver == true)
            //{
            //    return;
            //}
            //bool check = true;
            //switch(snake.CurrentDirection)
            //{
            //    case Direction.Left:
                    
            //}
        }
    }
}
