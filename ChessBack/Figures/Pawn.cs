
using System;
using System.Collections.Generic;
using System.Linq;
using GChees;

#nullable enable

class Pawn : Figure
{
    public override int Score { get => 1; }

    private Type _turnInto = typeof(Queen);
    public Type TurnInto
    {
        get => _turnInto;
        set
        {
            if(value.IsSubclassOf(typeof(Figure)) && value != typeof(Pawn))
            {
                _turnInto = value;
            }
        }
    }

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

    private readonly Dictionary<FigureColor, Compass> _commandToDirections = new()
    {
        {FigureColor.White, Compass.N},
        {FigureColor.Black, Compass.S},
    };

    private readonly (int _x, int _y) _directions;

    public Pawn(int x, int y, FigureColor command, IBoard board) : base(x, y, command, board)
    {
        _directions = new DirectionBuilder(this).Directions[_commandToDirections[command]];
    }

    public override HashSet<(int x, int y)> AttacedFields()
    {
        _chacheAttacedFields ??= theoreticalPossiblAttckFields().FilterInBoard(Board);
        return _chacheAttacedFields;
    }

    public override HashSet<(int x, int y)> GetPossibleMoves()
    {
        HashSet<(int, int)> values = AttacedFields().OnlyEnemies(this);
        (int x, int y) frontFigure = (Position.X + _directions._x, Position.Y + _directions._y);
        if (Board.Field[frontFigure.x, frontFigure.y] == null)
        {
            values.Add(frontFigure);
            frontFigure.x += _directions._x;
            frontFigure.y += _directions._y;
            if ( Board.IsValid(frontFigure.x, frontFigure.y) &&
                Board.Field[frontFigure.x, frontFigure.y] == null &&
                !Board.Logs.Contains(this))
            {
                values.Add(frontFigure);
            }
            (int x, int y)? enPassant = this.enPassant();
            if (enPassant != null)
            {
                values.Add((enPassant.Value.x, enPassant.Value.y));
            }
        }
        return values;
    }

    public override bool Move(int x, int y)
    {
        if (IsCanMove(x, y))
        {
            (int x, int y)? enPassant = this.enPassant();
            if (enPassant != null &&
                enPassant.Value.x == x &&
                enPassant.Value.y == y)
            {
                Board.Logs.Data.Last().Figure.DeliteFromTheBoard();
            }
            Position = (x, y);
            if (!Board.IsValid(x + _directions._x, y + _directions._y))
            {
                DeliteFromTheBoard();
                Figure newFigure = (Figure)Activator.CreateInstance(TurnInto, [Position.X, Position.Y, Command, Board]);

            }
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return "Pawn";
    }

    private HashSet<(int x, int y)> theoreticalPossiblAttckFields()
    {
        HashSet<(int x, int y)> values =
        [
            (Position.X - 1, Position.Y + _directions._y),
            (Position.X + 1, Position.Y + _directions._y),
        ];
        return values;
    }

    private (int x, int y)? enPassant()
    {
        if (Board.Logs.Data.LastOrDefault() is Log lastLog and 
            { Figure: Pawn pawn } && 
            pawn.Command != Command &&
            Math.Abs(lastLog.From.Y - lastLog.To.Y) == 2)
        {
            int differentX = Position.X - pawn.Position.X;
            int differentY = Position.Y - pawn.Position.Y;

            bool checkPosition =  Math.Abs(differentX) == 1 &&
                                  differentY == 0;
            if(checkPosition)
            {
                return (pawn.Position.X, (pawn.Position.Y + lastLog.From.Y) / 2 );
            }
        }
        return null;
    }
}
