using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleSnakeGame;

namespace ConsoleSnakeGame
{
    internal class Snake
    {
        public LinkedList<Point> points;
        private int initializedlentgh = 3;
        public Direction CurrentDirection { get; private set; }
        // Внутри класса Snake
        public Point Head => points.First();
        public Snake(Point startPosition , Direction direction)
        {
            points = new LinkedList<Point>();
            for (int i = 0; i <= initializedlentgh; i++) 
            {
                points.AddLast(new Point(startPosition.X - i, startPosition.Y - i));
            }
            CurrentDirection = direction;
        }
        public void ChangeDirecion(Direction newDirection)
        {
            bool isOpposite =
                        (CurrentDirection == Direction.Up && newDirection == Direction.Down) ||
                        (CurrentDirection == Direction.Down && newDirection == Direction.Up) ||
                        (CurrentDirection == Direction.Left && newDirection == Direction.Right) ||
                        (CurrentDirection == Direction.Right && newDirection == Direction.Left);

            if (!isOpposite)
                CurrentDirection = newDirection;
        }
        public bool CanMove(bool willEat = false)
        {
            Point nextHead = CurrentDirection switch
            {
                Direction.Up => new Point(Head.X, Head.Y - 1),
                Direction.Down => new Point(Head.X, Head.Y + 1),
                Direction.Left => new Point(Head.X - 1, Head.Y),
                Direction.Right => new Point(Head.X + 1, Head.Y),
                _ => throw new ArgumentOutOfRangeException()
            };

            var bodyToCheck = willEat ? points : points.SkipLast(1);

            return !bodyToCheck.Contains(nextHead);
        }
    }
}
