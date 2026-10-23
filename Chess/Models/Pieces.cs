using Chess.Core;

namespace Chess.Pieces
{
    public enum PieceColor
    {
        Black,
        White
    }

    public abstract class Piece
    {
        public PieceColor Color;
        public Position Position;

        protected Piece(PieceColor color)
        {
            Color = color;
        }

        public abstract List<Position> GetPseudoLegalMoves();
    }

    public class Pawn : Piece
    {
        public Pawn(PieceColor color) : base(color)
        {
        }

        public override List<Position> GetPseudoLegalMoves()
        {
            int direction;
            if (Color == PieceColor.White) direction = -1;
            else direction = 1;

            List<Position> moves = new List<Position>();
            moves.Add((new Position(Position.X, Position.Y + direction)));

            return moves;
        }
    }

    public class Rook : Piece
    {
        public Rook(PieceColor color) : base(color)
        {
        }
        public override List<Position> GetPseudoLegalMoves()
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
        public override List<Position> GetPseudoLegalMoves()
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
        public override List<Position> GetPseudoLegalMoves()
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
        public override List<Position> GetPseudoLegalMoves()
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
        public override List<Position> GetPseudoLegalMoves()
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
