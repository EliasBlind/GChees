using System.Collections.Generic;
using GChees;

#nullable enable

class Knight(int x, int y, FigureColor command, IBoard board) : Figure(x, y, command, board)
{
    public override int Score { get => 3; }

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

    public override HashSet<(int x, int y)> AttacedFields()
    {
        _chacheAttacedFields ??= theoreticalPossibleMoves().FilterInBoard(Board);
        return _chacheAttacedFields;
    }

    public override string ToString()
    {
        return "Knight";
    }

    private HashSet<(int x, int y)> theoreticalPossibleMoves()
    {
        HashSet<(int x, int y)> values = 
        [
            (Position.X - 2, Position.Y + 1),
            (Position.X - 1, Position.Y + 2),
        ];
        values.AddRotate(Position, 1);
        values.AddRotate(Position, 2);
        return values;
    }
}