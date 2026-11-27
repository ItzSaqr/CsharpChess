using Chess.Core;

namespace Chess.Pieces
{
    public enum PieceColor
    {
        Black,
        White
    }

    public enum PieceType // нужен для превращений
    {
        Queen,
        Rook,
        Bishop,
        Knight
    }

    public abstract class Piece
    {
        public PieceColor Color;

        public Position Position { get; internal set; }
        public bool HasMoved { get; internal set; }

        protected Piece(PieceColor color)
        {
            Color = color;
        }

        public abstract List<Position> GetMoveTargets();

        public virtual List<Position> GetAttackTargets() => GetMoveTargets();

        public static Piece CreatePiece(PieceType type, PieceColor color) => type switch
        {
            PieceType.Queen => new Queen(color),
            PieceType.Rook => new Rook(color),
            PieceType.Bishop => new Bishop(color),
            PieceType.Knight => new Knight(color),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        /// буква превращения из UCI ('q','r','b','n') в тип фигуры
        public static PieceType PromotionFromUci(char c) => c switch
        {
            'q' => PieceType.Queen,
            'r' => PieceType.Rook,
            'b' => PieceType.Bishop,
            'n' => PieceType.Knight,
            _ => throw new ArgumentException($"Неизвестная буква превращения: '{c}'", nameof(c))
        };
    }

    public class Pawn : Piece
    {
        public Pawn(PieceColor color) : base(color)
        {
        }

        public override List<Position> GetMoveTargets()
        {
            int direction;
            int startRow;
            if (Color == PieceColor.White)
            {
                direction = -1;
                startRow = 6;
            }
            else
            {
                direction = 1;
                startRow = 1;
            }

            List<Position> moves = new List<Position>();
            moves.Add((new Position(Position.X, Position.Y + direction)));

            if (Position.Y == startRow)
            {
                moves.Add(new Position(Position.X, Position.Y + 2 * direction));
            }

            return moves;
        }

        public override List<Position> GetAttackTargets()
        {
            int direction;
            if (Color == PieceColor.White) direction = -1;
            else direction = 1;

            List<Position> attacks = new List<Position>();
            attacks.Add(new Position(Position.X - 1, Position.Y + direction));
            attacks.Add(new Position(Position.X + 1, Position.Y + direction));

            return attacks;
        }
    }

    public class Rook : Piece
    {
        public Rook(PieceColor color) : base(color)
        {
        }

        public override List<Position> GetMoveTargets()
        {
            List<Position> moves = new List<Position>();

            for (int i = 0; i < 8; i++)
            {
                if (i != Position.X)
                    moves.Add(new Position(i, Position.Y));
                if (i != Position.Y)
                    moves.Add(new Position(Position.X, i));
            }

            return moves;
        }
    }

    public class Knight : Piece
    {
        public Knight(PieceColor color) : base(color)
        {
        }

        public override List<Position> GetMoveTargets()
        {
            List<Position> moves = new List<Position>();

            moves.Add(new Position(Position.X + 2, Position.Y + 1));
            moves.Add(new Position(Position.X + 2, Position.Y - 1));
            moves.Add(new Position(Position.X - 2, Position.Y + 1));
            moves.Add(new Position(Position.X - 2, Position.Y - 1));

            moves.Add(new Position(Position.X + 1, Position.Y + 2));
            moves.Add(new Position(Position.X + 1, Position.Y - 2));
            moves.Add(new Position(Position.X - 1, Position.Y + 2));
            moves.Add(new Position(Position.X - 1, Position.Y - 2));

            return moves;
        }
    }

    public class Bishop : Piece
    {
        public Bishop(PieceColor color) : base(color)
        {
        }

        public override List<Position> GetMoveTargets()
        {
            List<Position> moves = new List<Position>();

            for (int i = 0; i < 8; i++)
            {
                if (i != Position.X)
                {
                    moves.Add(new Position(i, Position.Y + (i - Position.X)));
                    moves.Add(new Position(i, Position.Y - (i - Position.X)));
                }
            }

            return moves;
        }
    }

    public class King : Piece
    {
        public King(PieceColor color) : base(color)
        {
        }

        public override List<Position> GetMoveTargets()
        {
            List<Position> moves = new List<Position>();

            moves.Add(new Position(Position.X + 1, Position.Y));
            moves.Add(new Position(Position.X + 1, Position.Y + 1));
            moves.Add(new Position(Position.X, Position.Y + 1));
            moves.Add(new Position(Position.X - 1, Position.Y + 1));
            moves.Add(new Position(Position.X - 1, Position.Y));
            moves.Add(new Position(Position.X - 1, Position.Y - 1));
            moves.Add(new Position(Position.X, Position.Y - 1));
            moves.Add(new Position(Position.X + 1, Position.Y - 1));

            return moves;
        }
    }

    public class Queen : Piece
    {
        public Queen(PieceColor color) : base(color)
        {
        }

        public override List<Position> GetMoveTargets()
        {
            List<Position> moves = new List<Position>();

            for (int i = 0; i < 8; i++)
            {

                if (i != Position.X)
                {
                    moves.Add(new Position(i, Position.Y));
                    moves.Add(new Position(i, Position.Y + (i - Position.X)));
                    moves.Add(new Position(i, Position.Y - (i - Position.X)));
                }
                if (i != Position.Y)
                    moves.Add(new Position(Position.X, i));
            }

            return moves;
        }
    }
}
