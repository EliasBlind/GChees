using System.Collections.Generic;

namespace GChees
{
    class Rook(int x, int y, FigureColor command, IBoard board) : Figure(x, y, command, board)
    {
        public override int Score { get => 5; }

        public override HashSet<(int x, int y)> AttacedFields()
        {
            return new DirectionBuilder(this).RookPreset().Build();
        }

        public override string ToString()
        {
            return "Rook";
        }
    }
}