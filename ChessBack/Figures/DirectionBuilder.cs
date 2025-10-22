using System;
using System.Collections.Generic;
using GChees;

#nullable enable

class DirectionBuilder(Figure figure)
    {
        private readonly Figure _figure = figure;
        private HashSet<(int x, int y)> _values = [];
        private readonly (int x, int y)[] _rookDirections = [(0, 1), (0, -1), (1, 0), (-1, 0)];
        private readonly (int x, int y)[] _bishopDirections = [(1, 1), (1, -1), (-1, -1), (-1, 1)];

        public readonly Dictionary<Compass, (int x, int y)> Directions = new()
        {
            {Compass.N, (0, 1) },
            {Compass.S, (0, -1) },
            {Compass.E, (1, 0) },
            {Compass.W, (-1, 0) },

            {Compass.NE, (1, 1) },
            {Compass.SE, (1, -1) },
            {Compass.SW, (-1, -1) },
            {Compass.NW, (-1, 1) },
        };

        public DirectionBuilder AddMovesInDirection(Compass direction, Func<Figure?, bool>? filter = null)
        {
            (int x, int y) = Directions[direction];
            addMovesInDirection(x, y, filter);
            return this;
        }

        public DirectionBuilder RookPreset()
        {
            usePreset(_rookDirections);
            return this;
        }

        public DirectionBuilder BishopPreset()
        {
            usePreset(_bishopDirections);
            return this;
        }

        public HashSet<(int x, int y)> Build()
        {
            return _values;
        }

        public DirectionBuilder Clear()
        {
            _values = [];
            return this;
        }

        private void usePreset((int x, int y)[] preset)
        {
            foreach ((int x, int y) in preset)
            {
                addMovesInDirection(x, y, null);
            }
        }

        private void addMovesInDirection(int dx, int dy, Func<Figure?, bool>? filter)
        {
            int currentX = _figure.Position.X + dx;
            int currentY = _figure.Position.Y + dy;

            filter ??= f => true;

            while (currentX >= 0 && currentX < _figure.Board.Field.GetLength(0) &&
                  currentY >= 0 && currentY < _figure.Board.Field.GetLength(1))
            {
                Figure? currentFigure = _figure.Board.Field[currentX, currentY];
                if (filter(currentFigure))
                {
                    _values.Add((currentX, currentY));
                }
                if (currentFigure != null)
                {
                    break;
                }
                currentX += dx;
                currentY += dy;
            }
        }
    }

    enum Compass
    {
        N,
        S,
        E,
        W,

        NE,
        SE,
        SW,
        NW,
    }