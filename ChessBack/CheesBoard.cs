
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Documents;

#nullable enable

namespace GChees
{
    interface IBoard
    {
        public HashSet<Figure> Figures { get; }
        public Figure?[,] Field { get; }
        public ILogs Logs { get; }
        public FigureColor TurnToMove { get; }
        public bool Move(Figure figure, int x, int y);
        public void AddFigure(Figure figure);
        public void RemoveFigure(Figure figure);
        public bool IsValid(int x, int y);
        public bool IsPat(FigureColor color);
        public void UpdateData(Figure figure);
        public bool IsLose(FigureColor color);
    }

    class CheesBoard : IBoard
    {
        public HashSet<Figure> Figures { get; private set; }
        public Figure?[,] Field { get; private set; }
        public ILogs Logs { get; private set; }
        public FigureColor TurnToMove { get; private set; }
        private HashSet<LogSnapshot> _snapshots = [];
        private HashSet<Figure> _delitedFigure = [];

        public CheesBoard(int width, int height)
        {
            if (width <= 1 || height <= 1)
            {
                throw new Exception("Incorrect value");
            }
            Field = new Figure[width, height];
            Logs = new Logs();
            TurnToMove = FigureColor.White;
            Figures = [];
        }

        public bool Move(Figure figure, int x, int y)
        {
            (int, int) from = figure.Position;
            bool imposibleMove = figure.Command != TurnToMove ||
                                 !figure.Move(x, y) ||
                                 Figures.Where(king => king is King && king.Command == figure.Command)
                                        .All(king => king.Position.FieldIsAttak(this, king.Command));
            if (imposibleMove)
            {
                _snapshots.Restore();
                return false;
            }
            _snapshots.Update(figure);
            foreach (Figure f in _delitedFigure)
            {
                _snapshots.Remove(f);
            }
            TurnToMove = TurnToMove.Next();
            Logs.AddLog(from, (x, y), figure);
            return true;
        }

        public void UpdateData(Figure figure)
        {
            _snapshots.Update(figure);
        }

        public bool IsValid(int x, int y)
        {
            return x >= 0 &&
                   y >= 0 &&
                   x < Field.GetLength(0) &&
                   y < Field.GetLength(1);
        }

        public void AddFigure(Figure figure)
        {
            Figures.Add(figure);
            _snapshots.Add(new LogSnapshot(figure));
        }

        public void RemoveFigure(Figure figure)
        {
            Figures.Remove(figure);
            _delitedFigure.Add(figure);
        }

        public bool IsPat(FigureColor color)
        {
            return !Figures.Where(figure => figure.Command == color)
                          .Any(figure => figure.GetPossibleMoves().Count > 0);
        }

        public bool IsLose(FigureColor color)
        {
            HashSet<Figure> figures = [.. Figures.Where(figure => figure.Command == color)];
            King? king = figures.FirstOrDefault(figure => figure is King) as King;
            if(king == null)
            {
                return true;
            }
            else if (!king.Position.FieldIsAttak(king.Board, color) || 
                    king.GetPossibleMoves().Any(field => !field.FieldIsAttak(king.Board, color)))
            {
                return false;
            }
            else
            {
                figures.Remove(king);
            }

            foreach (Figure figure in figures)
            {
                foreach ((int x, int y) in figure.GetPossibleMoves())
                {
                    figure.Move(x, y);
                    if (!king.Position.FieldIsAttak(king.Board, color))
                    {
                        return false;
                    }
                    _snapshots.Restore();
                }
            }
            return true;
        }
    }
}