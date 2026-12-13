using System;
using System.Collections.Generic;
using System.Text;

namespace PB95_Worm
{
    internal class GameState
    {
        public int Rows { get; } // Variable pour les lignes
        public int Cols { get; } // Variable pour les colonnes
        public GridValue[,] Grid { get; } 
        public Direction Dir { get; private set; } // Variable pour la direction
        public int Score { get; private set; } // Variable pour le score
        public bool GameOver { get; private set; }
        public int SnakeSpeed { get; private set; } = 300; // Variable pour la vitesse du serpent

        private readonly LinkedList<Direction> dirChanges = new LinkedList<Direction>();
        private readonly LinkedList<Position> wormPositions = new LinkedList<Position>();
        private readonly Random random = new Random();


        public GameState(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            Grid = new GridValue[rows, cols];
            Dir = Direction.Right;

            AddWorm();
            AddFood();
        }

        private void AddWorm()
        {
            int r = Rows / 2;

            for (int c = 1; c <= 3; c++)
            {
                Grid[r, c] = GridValue.Worm;
                wormPositions.AddFirst(new Position(r, c));
            }
        }

        private IEnumerable<Position> EmptyPositions()
        {
            for (int r = 0; r <Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (Grid[r, c] == GridValue.Empty)
                    {
                        yield return new Position(r, c);
                    }
                }
            }
        }

        private void AddFood()
        {
            List<Position> empty = new List<Position>(EmptyPositions());

            if (empty.Count == 0)
            {
                return;
            }

            Position pos = empty[random.Next(empty.Count)];
            Grid[pos.Row, pos.Col] = GridValue.Food;
        }


        public void ChangeSnakeSpeed(int SPEED)
        {
            SnakeSpeed = SPEED;
        }

        public Position HeadPosition()
        {
            return wormPositions.First.Value;
        }

        public Position TailPosition()
        {
            return wormPositions.Last.Value;
        }

        public IEnumerable<Position> WormPositions()
        {
            return wormPositions;
        }

        private void AddHead(Position pos)
        {
            wormPositions.AddFirst(pos);
            Grid[pos.Row, pos.Col] = GridValue.Worm;
        }

        private void RemoveTail()
        {
            Position tail = wormPositions.Last.Value;
            Grid[tail.Row, tail.Col] = GridValue.Empty;
            wormPositions.RemoveLast();
        }

        private Direction GetLastDirection()
        {
            if (dirChanges.Count == 0)
            {
                return Dir;
            }

            return dirChanges.Last.Value;
        }

        private bool CanChangeDirection(Direction dir)
        {
            if (dirChanges.Count == 2)
            {
                return false;
            }

            Direction lastDir = GetLastDirection();
            return dir != lastDir && dir != lastDir.Opposite();
        }

        public void ChangeDirection(Direction dir)
        {
            if (CanChangeDirection(dir))
            {
                dirChanges.AddLast(dir);
            }
            
        }

        private bool OutsideGrid(Position pos)
        {
            return pos.Row < 0 || pos.Row >= Rows || pos.Col < 0 || pos.Col >= Cols;
        }

        private GridValue WillHit(Position newHeadPos)
        {
            if (OutsideGrid(newHeadPos))
            {
                return GridValue.Outside;
            }
            if (newHeadPos == TailPosition())
            {
                return GridValue.Empty;
            }


            return Grid[newHeadPos.Row, newHeadPos.Col];
        }

        public void Move()
        {
            if (dirChanges.Count > 0)
            {
                Dir = dirChanges.First.Value;
                dirChanges.RemoveFirst();
            }

            Position newHeadPos = HeadPosition().Translate(Dir);
            GridValue hit = WillHit(newHeadPos);


            if (hit == GridValue.Outside || hit == GridValue.Worm)
            {
                GameOver = true;
            }
            else if (hit == GridValue.Empty)
            {
                RemoveTail();
                AddHead(newHeadPos);
            }
            else if (hit == GridValue.Food)
            {
                AddHead(newHeadPos);
                Score++;
                AddFood();
            }
        }
    }
}
