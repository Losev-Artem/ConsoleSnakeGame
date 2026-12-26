using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace ConsoleSnakeGame
{
    internal class GameEngine
    {
        public string path = @"C:\Users\user\projects\algoritmes\myGame\ConsoleSnakeGame\ConsoleSnakeGame\RecordsFile\Record.txt";
        //как бы path должен быть private + там типо это свойством , но мне так лень его инициализировать и делать с ним что то поэтому просто публик
        public int Score { get; private set; }
        public string BestScore { get;  set; }
        private readonly Random _random = new();
        public Snake snake { get; private set; }
        public Point Food { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public bool IsGameOver { get;  set; }
        public GameEngine(int width, int height)
        {
            Width = width;
            Height = height;
            Point startpoint = new Point(width / 2, height / 2);
            snake = new Snake(startpoint, Direction.Right);

            SpawnFood();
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
            while (snake.points.Contains(candidate));

            Food = candidate;
        }

        public void Update()
        {
            if (IsGameOver == true)
            {
                return;
            }
            Point NextHead = snake.GetNextHead();

            if (NextHead.X <= 0 || NextHead.X >= Width - 1 ||
                NextHead.Y <= 0 || NextHead.Y >= Height - 1)
            {
                IsGameOver = true;
            }
            bool willEat = (NextHead == Food);

            if (!snake.CanMove(willEat))
            {
                IsGameOver = true;
                return;
            }

            if (willEat)
            {
                snake.Grow();
                Score += 10;
                SpawnFood();
                if(Score > 100)
                {
                    
                }
            }
            else
            {
                snake.Move();
            }
        }

    }
}
