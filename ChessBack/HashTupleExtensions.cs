using System;
using System.Collections.Generic;
using System.Linq;

namespace GChees
{
    readonly struct LogSnapshot(Figure figure)
    {
        public readonly Figure Figure = figure;
        public readonly (int x, int y) Position = figure.Position;
    }

    static class HashTupleExtensions
    {
        public static HashSet<(int x, int y)> FilterInBoard(this HashSet<(int x, int y)> values, IBoard board)
        {
            return [.. values.Where(item =>
            item.x >= 0 &&
            item.y >= 0 &&
            item.x < board.Field.GetLength(0) &&
            item.y < board.Field.GetLength(1)
            )];
        }

        public static HashSet<(int x, int y)> RemoveFriendlyFier(this HashSet<(int x, int y)> values, Figure figure)
        {
            return [.. values.Where(item =>
            figure.Board.Field[item.x, item.y]?.Command != figure.Command ||
            figure.Board.Field[item.x, item.y]?.Command == null
            )];
        }

        public static HashSet<(int x, int y)> RemoveAttackedFileds(this HashSet<(int x, int y)> values, IBoard board, FigureColor friendColor)
        {
            return [.. values.Where(item => !FieldIsAttak(item, board, friendColor))];
        }

        public static bool FieldIsAttak(this (int x, int y) field, IBoard board, FigureColor friendColor)
        {
            foreach (Figure figure in board.Figures)
            {
                if (figure.Command != friendColor &&
                    figure.AttacedFields().Contains(field))
                {
                    return true;
                }
            }
            return false;
        }
        public static HashSet<(int x, int y)> OnlyEnemies(this HashSet<(int x, int y)> values, Figure figure)
        {
            return [.. values.Where(item =>
            figure.Board.Field[item.x, item.y] != null &&
            figure.Board.Field[item.x, item.y]?.Command != figure.Command
        )];
        }

        public static void AddRotate(this HashSet<(int x, int y)> pivots, (int x, int y) rotation, int step = 2)
        {
            HashSet<(int, int)> buffer = [];

            foreach ((int x, int y) in pivots)
            {
                if (step < 0)
                {
                    throw new Exception($"Incorrect value, {nameof(step)} : {step}");
                }
                step %= 4;

                int relativeX = x - rotation.x;
                int relativeY = y - rotation.y;
                double angleInRadians = step * Math.PI / 2;

                double newRelativeX = relativeX * Math.Cos(angleInRadians) + relativeY * Math.Sin(angleInRadians);
                double newRelativeY = -relativeX * Math.Sin(angleInRadians) + relativeY * Math.Cos(angleInRadians);

                int resX = (int)Math.Round(rotation.x + newRelativeX);
                int resY = (int)Math.Round(rotation.y + newRelativeY);

                buffer.Add((resX, resY));
            }

            foreach (var item in buffer)
            {
                pivots.Add(item);
            }
        }

        public static HashSet<LogSnapshot> Snapshot(this HashSet<Figure> figures)
        {
            HashSet<LogSnapshot> snapshot = [];
            foreach (Figure figure in figures)
            {
                LogSnapshot data = new(figure);
                snapshot.Add(data);
            }
            return snapshot;
        }

        public static void Remove(this HashSet<LogSnapshot> logs, Figure figure)
        {
            foreach (LogSnapshot log in logs)
            {
                if (log.Figure == figure)
                {
                    logs.Remove(log);
                    break;
                }
            }
        }

        public static void Update(this HashSet<LogSnapshot> logs, Figure figure)
        {
            logs.Remove(figure);
            logs.Add(new LogSnapshot(figure));
        }

        public static void Restore(this HashSet<LogSnapshot> logs)
        {
            foreach (LogSnapshot log in logs)
            {
                log.Figure.Position = log.Position;
                log.Figure.Board.Figures.Add(log.Figure);
            }
        }

        public static T Next<T>(this T src) where T : Enum
        {
            var values = Enum.GetValues(src.GetType()).Cast<T>().ToList();
            int index = values.IndexOf(src);
            return values.Count - 1 == index ? values[0] : values[index + 1];
        }

        public static int Score(this HashSet<Figure> figures, FigureColor color)
        {
            int result = 0;
            foreach (Figure figure in figures)
            {
                if(figure.Command == color)
                {
                    result += figure.Score;
                }
            }
            return result;
        }

    }

}