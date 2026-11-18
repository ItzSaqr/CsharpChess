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

        public (Position From, Position To)? LastMove { get; set; }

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

        public void SetupInitialState()
        {
            // Чёрные фигуры
            PlacePiece(new Rook(PieceColor.Black), new Position(0, 0));
            PlacePiece(new Knight(PieceColor.Black), new Position(1, 0));
            PlacePiece(new Bishop(PieceColor.Black), new Position(2, 0));
            PlacePiece(new Queen(PieceColor.Black), new Position(3, 0));
            PlacePiece(new King(PieceColor.Black), new Position(4, 0));
            PlacePiece(new Bishop(PieceColor.Black), new Position(5, 0));
            PlacePiece(new Knight(PieceColor.Black), new Position(6, 0));
            PlacePiece(new Rook(PieceColor.Black), new Position(7, 0));

            for (int x = 0; x < 8; x++)
            {
                // Чёрные пешки
                PlacePiece(new Pawn(PieceColor.Black), new Position(x, 1));

                // Белые пешки
                PlacePiece(new Pawn(PieceColor.White), new Position(x, 6));
            }

            // Белые фигуры
            PlacePiece(new Rook(PieceColor.White), new Position(0, 7));
            PlacePiece(new Knight(PieceColor.White), new Position(1, 7));
            PlacePiece(new Bishop(PieceColor.White), new Position(2, 7));
            PlacePiece(new Queen(PieceColor.White), new Position(3, 7));
            PlacePiece(new King(PieceColor.White), new Position(4, 7));
            PlacePiece(new Bishop(PieceColor.White), new Position(5, 7));
            PlacePiece(new Knight(PieceColor.White), new Position(6, 7));
            PlacePiece(new Rook(PieceColor.White), new Position(7, 7));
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

                // взятие на проходе
                if (LastMove is { } last)
                {
                    var movedPawn = this[last.To].Piece;
                    bool enemyDoublePush =
                        movedPawn is Pawn &&
                        movedPawn.Color != color &&
                        Math.Abs(last.To.Y - last.From.Y) == 2;

                    if (enemyDoublePush &&
                        last.To.Y == from.Y &&
                        Math.Abs(last.To.X - from.X) == 1)
                    {
                        var epTarget = new Position(last.To.X, from.Y + direction);
                        if (!this[epTarget].IsOccupied)
                            moves.Add(epTarget);
                    }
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

            if (piece is King && !piece.HasMoved)
            {
                moves.AddRange(GetCastlingMoves(color));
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

        public List<Position> GetCastlingMoves(PieceColor color)
        {
            var enemy = color == PieceColor.White ? PieceColor.Black : PieceColor.White;
            Position kingPos = FindKing(color);
            int y = kingPos.Y;
            var moves = new List<Position>();

            // под шахом рокироваться нельзя (проходные клетки проверяются ниже,
            // финальная — фильтром легальности в ChessGame)
            if (IsSquareAttacked(kingPos, enemy))
                return moves;

            var rook = this[new Position(7, y)].Piece as Rook;

            // короткая: ладья на h, поля f,g пусты, f не бьётся
            if (rook is not null && !rook.HasMoved && rook.Color == color)
            {
                if (!this[new Position(5, y)].IsOccupied &&
                    !this[new Position(6, y)].IsOccupied &&
                    !IsSquareAttacked(new Position(5, y), enemy))
                {
                    moves.Add(new Position(6, y));
                }
            }

            rook = this[new Position(0, y)].Piece as Rook;
            // длинная: ладья на a, поля b,c,d пусты, d не бьётся
            if (rook is not null && !rook.HasMoved && rook.Color == color)
            {
                if (!this[new Position(1, y)].IsOccupied &&
                    !this[new Position(2, y)].IsOccupied &&
                    !this[new Position(3, y)].IsOccupied &&
                    !IsSquareAttacked(new Position(3, y), enemy))
                {
                    moves.Add(new Position(2, y));
                }
            }

            return moves;
        }

        public bool IsInCheck(PieceColor color)
        {
            var kingPosition = FindKing(color);
            PieceColor opponentColor;
            if (color == PieceColor.White) opponentColor = PieceColor.Black;
            else opponentColor = PieceColor.White;
            return IsSquareAttacked(kingPosition, opponentColor);
        }

        public IEnumerable<(Position position, Piece piece)> GetPieces(PieceColor color)
        {
            foreach (var square in squares)
            {
                if (!square.IsOccupied) continue;
                var piece = square.Piece!;
                if (piece.Color == color)
                    yield return (piece.Position, piece);
            }
        }

        public void PlacePiece(Piece piece, Position position)
        {
            if (!position.IsValid)
                throw new ArgumentException("Invalid position.");

            if (this[position].IsOccupied)
                throw new InvalidOperationException(
                    "Square is already occupied.");

            piece.Position = position;
            this[position].SetPiece(piece);
        }

        public void MovePiece(Position from, Position to)
        {
            if (!from.IsValid || !to.IsValid)
                throw new ArgumentException("Invalid position.");

            var fromSquare = this[from];
            var toSquare = this[to];
            if (!fromSquare.IsOccupied)
                throw new InvalidOperationException("No piece at the source position.");

            var piece = fromSquare.Piece!;

            if (toSquare.IsOccupied && toSquare.Piece!.Color == piece.Color)
                throw new ArgumentException("Cannot capture own piece.");

            fromSquare.SetPiece(null);
            toSquare.SetPiece(null);
            toSquare.SetPiece(piece);
            piece.Position = to;
        }
    }
}
