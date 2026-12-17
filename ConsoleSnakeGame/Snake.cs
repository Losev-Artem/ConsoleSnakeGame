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
        private Direction _lastMoveDirection;
        public LinkedList<Point> points;
        private int initializedlentgh = 3;
        public Point? LastTail;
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
            _lastMoveDirection = direction;
        }
        public void ChangeDirecion(Direction newDirection) 
        {
            bool isOpposite =
                (_lastMoveDirection == Direction.Up && newDirection == Direction.Down) ||
                (_lastMoveDirection == Direction.Down && newDirection == Direction.Up) ||
                (_lastMoveDirection == Direction.Left && newDirection == Direction.Right) ||
                (_lastMoveDirection == Direction.Right && newDirection == Direction.Left);

            if (!isOpposite)
            {
                CurrentDirection = newDirection;
            }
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
        public Point GetNextHead()
        {
            return CurrentDirection switch
            {
                Direction.Up => new Point(Head.X, Head.Y - 1),
                Direction.Down => new Point(Head.X, Head.Y + 1),
                Direction.Left => new Point(Head.X - 1, Head.Y),
                Direction.Right => new Point(Head.X + 1, Head.Y),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        public void Move()
        {
            Point NextHead = GetNextHead();
            LastTail = points.Last!.Value; // если уже сохраняешь хвост для рендера
            points.AddFirst(NextHead);
            //LastTail = points.Last();
            points.RemoveLast();
            _lastMoveDirection = CurrentDirection;
        }
        public void Grow()
        {
            Point NextHead = GetNextHead();
            LastTail = null;
            points.AddFirst(NextHead);

            _lastMoveDirection = CurrentDirection;
        }
    }
}
