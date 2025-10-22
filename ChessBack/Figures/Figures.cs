
using System;
using System.Collections.Generic;

#nullable enable

namespace GChees
{
    abstract class Figure
    {
        public abstract int Score { get; }
        public readonly FigureColor Command;
        public readonly IBoard Board;

        private (int X, int Y) _position;
        public virtual (int X, int Y) Position
        {
            get => _position;

            set
            {
                ValidatePozition(value.X, value.Y);
                Board.Field[Position.X, Position.Y] = null;
                Figure? figure = Board.Field[value.X, value.Y];
                if (figure != null)
                {
                    Board.RemoveFigure(figure);
                }
                Board.Field[value.X, value.Y] = this;
                _position = value;
            }
        }

        public Figure(int x, int y, FigureColor command, IBoard board)
        {
            Board = board;
            if (Board.Field[x, y] != null)
            {
                throw new Exception($"Field [{x}, {y}] is ocupaed");
            }
            Command = command;
            Position = (x, y);
            Board.AddFigure(this);
        }

        public virtual HashSet<(int x, int y)> GetPossibleMoves()
        {
            return AttacedFields().RemoveFriendlyFier(this);
        }

        public abstract HashSet<(int x, int y)> AttacedFields();

        public bool IsCanMove(int x, int y)
        {
            return GetPossibleMoves().Contains((x, y));
        }

        public virtual bool Move(int x, int y)
        {
            bool movePosible = IsCanMove(x, y);
            if (movePosible)
            {
                Position = (x, y);
            }
            return movePosible;
        }

        public void DeliteFromTheBoard()
        {
            Board.RemoveFigure(this);
            Board.Field[Position.X, Position.Y] = null;
        }

        public override string ToString() => $"Color : {Command}. Pozition : {Position}";

        protected void ValidatePozition(int x, int y)
        {
            if (!Board.IsValid(x, y))
            {
                throw new Exception($"Incorrect value {nameof(x)} : {x} or {nameof(y)} : {y}");
            }
        }
    }

    enum FigureColor
    {
        White,
        Black,
    }
}