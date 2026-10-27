using Chess.Core;
using Chess.Pieces;

namespace Chess.Chessboard
{
    public class Square
    {
        public Piece? Piece { get; private set; }

        public bool IsOccupied => Piece is not null;

        public void SetPiece(Piece? piece)
        {
            if (piece is not null && IsOccupied)
                throw new InvalidOperationException("Square is already occupied.");
            Piece = piece;
        }
    }

    public class Board
    {
        private readonly Square[,] squares = new Square[8, 8];

        public Board()
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    squares[x, y] = new Square();
                }
            }
        }

        public Square this[Position position] => squares[position.X, position.Y];

        public bool IsPathClear(Position from, Position to)
        {
            int dx = Math.Sign(to.X - from.X);
            int dy = Math.Sign(to.Y - from.Y);

            int diffX = Math.Abs(to.X - from.X);
            int diffY = Math.Abs(to.Y - from.Y);

            bool isStraight = dx == 0 || dy == 0;
            bool isDiagonal = diffX == diffY;

            if ((!isStraight && !isDiagonal) || from == to)
                return false;

            var current = new Position(
                from.X + dx,
                from.Y + dy
            );

            while (current != to)
            {
                if (this[current].IsOccupied)
                    return false;

                current = new Position(
                    current.X + dx,
                    current.Y + dy
                );
            }

            return true;
        }

        public List<Position> GetPseudoLegalMoves(Position from)
        {
            var moves = new List<Position>();
            if (!this[from].IsOccupied || !from.IsValid) return moves;

            Piece piece = this[from].Piece!;
            PieceColor color = piece.Color;

            if (piece is Pawn) // special handling for pawns
            {
                int direction;
                if (color == PieceColor.White) direction = -1;
                else direction = 1;

                foreach (var move in piece.GetMoveTargets())
                {
                    if (!move.IsValid) continue;
                    if (this[move].IsOccupied) continue;

                    if (Math.Abs(move.Y - from.Y) == 2)
                    {
                        var middle = new Position(from.X, from.Y + direction);

                        if (this[middle].IsOccupied) continue;
                    }

                    moves.Add(move);
                }

                foreach (var attack in piece.GetAttackTargets())
                {
                    if (!attack.IsValid) continue;
                    var target = this[attack].Piece;

                    if (target is not null && target.Color != color)
                        moves.Add(attack);
                }

                return moves;
            }

            var pieceMoves = piece.GetMoveTargets();

            foreach (var move in pieceMoves)
            {
                if (!move.IsValid) continue;
                if (this[move].IsOccupied && this[move].Piece!.Color == color) continue;

                if (piece is Rook || piece is Bishop || piece is Queen)
                {
                    if (!IsPathClear(from, move))
                        continue;
                }
                moves.Add(move);
            }

            return moves;
        }

        public bool IsSquareAttacked(Position position, PieceColor byColor)
        {
            if (!position.IsValid)
                return false;

            foreach (var square in squares)
            {
                if (!square.IsOccupied) continue;

                var piece = square.Piece!;

                if (piece.Color != byColor) continue;

                var attackTargets = piece.GetAttackTargets();

                if (!attackTargets.Contains(position)) continue;

                if (piece is Rook or Bishop or Queen)
                {
                    if (!IsPathClear(piece.Position, position))
                        continue;
                }

                return true;
            }

            return false;
        }

        public Position FindKing(PieceColor color)
        {
            foreach (var square in squares)
            {
                if (!square.IsOccupied) continue;
                var piece = square.Piece!;
                if (piece.Color == color && piece is King)
                    return piece.Position;
            }
            throw new InvalidOperationException($"King of color {color} not found on the board.");
        }

        public bool IsInCheck(PieceColor color)
        {
            var kingPosition = FindKing(color);
            PieceColor opponentColor;
            if (color == PieceColor.White) opponentColor = PieceColor.Black;
            else opponentColor = PieceColor.White;
            return IsSquareAttacked(kingPosition, opponentColor);
        }

        public bool IsInStalemate(PieceColor color)
        {
            if (IsInCheck(color)) return false;
            var kingPosition = FindKing(color);

            PieceColor opponentColor;
            if (color == PieceColor.White) opponentColor = PieceColor.Black;
            else opponentColor = PieceColor.White;

            var kingMoves = GetPseudoLegalMoves(kingPosition);
            foreach (var move in kingMoves)
            {
                if (!IsSquareAttacked(move, opponentColor)) return false;
            }

            return true;
        }

        public bool IsInCheckmate(PieceColor color)
        {
            if (IsInCheck(color) && IsInStalemate(color)) return true;
            else return false;
        }
    }
}
