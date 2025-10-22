
using System.Collections.Generic;
using GChees;

class Queen(int x, int y, FigureColor command, IBoard board) : Figure(x, y, command, board)
{
    public override int Score { get => 9; }

    public override HashSet<(int x, int y)> AttacedFields()
    {
        return new DirectionBuilder(this)
                   .BishopPreset()
                   .RookPreset()
                   .Build();
    }

    public override string ToString()
    {
        return "Queen";
    }
}