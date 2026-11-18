using Chess.Pieces;
using Chess.Chessboard;
using Chess.Core;

namespace Chess.Game
{
    public class ChessGame
    {
        public Board Board { get; }

        public PieceColor CurrentTurn { get; private set; }
            = PieceColor.White;

        public ChessGame()
        {
            Board = new Board();
            Board.SetupInitialState();
        }


        public bool IsCheckmate(PieceColor color)
        {
            return Board.IsInCheck(color) &&
                   !HasLegalMoves(color);
        }

        public bool IsStalemate(PieceColor color)
        {
            return !Board.IsInCheck(color) &&
                   !HasLegalMoves(color);
        }

        public List<Position> GetLegalMoves(Position from)
        {
            if (!from.IsValid)
                return new List<Position>();

            var piece = Board[from].Piece;

            if (piece is null)
                return new List<Position>();

            var pseudoLegalMoves = Board.GetPseudoLegalMoves(from);
            var legalMoves = new List<Position>();

            foreach (var to in pseudoLegalMoves)
            {
                // взятие на проходе: снимаемая пешка стоит не на целевой клетке
                bool isEnPassant = piece is Pawn &&
                                   from.X != to.X &&
                                   !Board[to].IsOccupied;
                var epCapturePos = new Position(to.X, from.Y);
                var capturedPiece = isEnPassant
                    ? Board[epCapturePos].Piece
                    : Board[to].Piece;

                Board.MovePiece(from, to);
                if (isEnPassant)
                    Board[epCapturePos].SetPiece(null);

                bool leavesKingInCheck = Board.IsInCheck(piece.Color);

                Board.MovePiece(to, from);
                if (isEnPassant && capturedPiece is not null)
                {
                    capturedPiece.Position = epCapturePos;
                    Board[epCapturePos].SetPiece(capturedPiece);
                }

                if (capturedPiece is not null && !isEnPassant)
                {
                    capturedPiece.Position = to;
                    Board[to].SetPiece(capturedPiece);
                }

                if (!leavesKingInCheck)
                    legalMoves.Add(to);
            }

            return legalMoves;
        }

        public bool TryMakeMove(Position from, Position to)
        {
            var piece = Board[from].Piece;

            if (piece is null || piece.Color != CurrentTurn)
                return false;

            if (!GetLegalMoves(from).Contains(to))
                return false;

            bool isEnPassant = piece is Pawn &&
                               from.X != to.X &&
                               !Board[to].IsOccupied;

            Board.MovePiece(from, to);

            // взятие на проходе: убрать пешку, прошедшую мимо
            if (isEnPassant)
                Board[new Position(to.X, from.Y)].SetPiece(null);

            CurrentTurn = CurrentTurn == PieceColor.White
                ? PieceColor.Black
                : PieceColor.White;

            Board.LastMove = (from, to);

            piece.HasMoved = true;

            if (piece is King && Math.Abs(from.X - to.X) == 2)
            {
                int y = from.Y;
                bool isKingside = to.X > from.X;

                int rookFromX = isKingside ? 7 : 0;
                int rookToX = isKingside ? to.X - 1 : to.X + 1;

                var rookFrom = new Position(rookFromX, y);
                var rookTo = new Position(rookToX, y);

                var rook = Board[rookFrom].Piece;
                Board.MovePiece(rookFrom, rookTo);
                if (rook is not null) rook.HasMoved = true;
            }

            return true;
        }

        private bool HasLegalMoves(PieceColor color)
        {
            var pieces = Board.GetPieces(color);

            foreach (var piece in pieces)
            {
                if (GetLegalMoves(piece.position).Any())
                    return true;
            }

            return false;
        }
    }
}
