using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GChees
{
    internal class ChessBuilder(IBoard board, FigureColor color)
    {
        private readonly IBoard _board = board;
        private FigureColor _color = color;
        private int _y = color == FigureColor.White ? 0 : 7;
        public bool NextX = true;

        public FigureColor Command { get => _color; }

        public ChessBuilder CreatePawn(int x)
        {
            new Pawn(x, _y, Command, _board);
            return this;
        }

        public ChessBuilder CreateRook(int x)
        {
            new Rook(x, _y, Command, _board);
            return this;
        }

        public ChessBuilder CreateBishop(int x)
        {
            new Bishop(x, _y, Command, _board);
            return this;
        }

        public ChessBuilder CreateKing(int x)
        {
            new King(x, _y, Command, _board);
            return this;
        }

        public ChessBuilder CreateKnight(int x)
        {
            new Knight(x, _y, Command, _board);
            return this;
        }

        public ChessBuilder CreateQueen(int x)
        {
            new Queen(x, _y, Command, _board);
            return this;
        }

        public IBoard Build()
        {
            return _board;
        }

        public ChessBuilder PawnPreset()
        {
            int y = _color == FigureColor.White? 1 : 6;
            for(int x = 0; x < _board.Field.GetLength(0); x++)
            {
                new Pawn(x, y, Command, _board);
            }
            return this;
        }

        public ChessBuilder SetColor(FigureColor color)
        {
            _y = color == FigureColor.White ? 0 : 7;
            _color = color;
            return this;
        }
    }
}
