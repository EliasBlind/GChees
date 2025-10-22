using System;
using System.Collections.Generic;
using System.Linq;
using GChees;

#nullable enable

class King(int x, int y, FigureColor command, IBoard board) : Figure(x, y, command, board)
{
    public override int Score { get => 0; }

    public override (int X, int Y) Position
    {
        get => base.Position;

        set
        {
            _chacheAttacedFields = null;
            base.Position = value;
        }
    }
    private HashSet<(int x, int y)>? _chacheAttacedFields = null;

    public override HashSet<(int x, int y)> GetPossibleMoves()
    {
        HashSet < (int x, int y) >  values = base.GetPossibleMoves().RemoveAttackedFileds(Board, Command);
        if (!Board.Logs.Contains(this))
        {
            addCastlingMoves(values);
        }
        return values;
    }

    public override HashSet<(int x, int y)> AttacedFields()
    {
        _chacheAttacedFields ??= theoreticalPossibleMoves().FilterInBoard(Board);
        return _chacheAttacedFields;
    }

    public override bool Move(int x, int y)
    {

        if (GetPossibleMoves().Contains((x, y)))
        {
            if (!AttacedFields().Contains((x, y)))
            {
                HashSet<(int, int)> rooks = rooksPosibleToCastle();
                (int x, int y) rookPosition = castilingTo(rooks);
                Figure? rook = Board.Field[rookPosition.x, rookPosition.y];
                if (rook != null)
                {
                    if (Position.X < x)
                    {
                        rook.Position = (x - 1, y);
                    }
                    else
                    {
                        rook.Position = (x + 1, y);
                    }

                    Board.UpdateData(rook);
                }
            }
            Position = (x, y);
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return "King";
    }

    private (int x, int y) castilingTo(HashSet<(int x, int y)> rooks)
    {
        if (rooks.Count == 1)
        {
            return rooks.ElementAt(0);   
        }
        (int x, int y) first = rooks.ElementAt(0);
        (int x, int y) secend = rooks.ElementAt(1);
        int df = Math.Abs(Position.X - first.x);
        int ds = Math.Abs(Position.X - secend.x);
        if (df <  ds)
        {
            return first;
        }
        return secend;
    }

    private HashSet<(int x, int y)> theoreticalPossibleMoves()
    {
        HashSet<(int, int)>  possibleMoves = [];
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;
                possibleMoves.Add((Position.X + x, Position.Y + y));
            }
        }
        return possibleMoves;
    }

    private void addCastlingMoves(HashSet<(int x, int y)> possibleMoves)
    {
        HashSet<(int x, int y)> rooksPozition = rooksPosibleToCastle();
        foreach ((int x, int y) in rooksPozition)
        {
            possibleMoves.Add(((Position.X + x + 1) / 2, Position.Y));
        }
    }

    private HashSet<(int x, int y)> rooksPosibleToCastle()
    {
        HashSet<(int x, int y)> rooksPozition = [.. new DirectionBuilder(this)
                                        .AddMovesInDirection(Compass.E, f => f is Rook)
                                        .AddMovesInDirection(Compass.W, f => f is Rook)
                                        .Build()
                                        .Where(position => rookIsCanCastle(Board.Field[position.x, position.y]))];
        return rooksPozition;
    }

    private bool rookIsCanCastle(Figure? figure)
    {
        if (figure is Rook rook)
        {
            if (!Board.Logs.Contains(rook) &&
                rook.Command == Command)
            {
                return true;
            }
        }
        return false;
    }
}
