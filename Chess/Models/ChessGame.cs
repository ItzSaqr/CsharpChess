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
                var capturedPiece = Board[to].Piece;

                Board.MovePiece(from, to);

                bool leavesKingInCheck = Board.IsInCheck(CurrentTurn);

                Board.MovePiece(to, from);

                if (capturedPiece is not null)
                    Board[to].SetPiece(capturedPiece);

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

            Board.MovePiece(from, to);

            CurrentTurn = CurrentTurn == PieceColor.White
                ? PieceColor.Black
                : PieceColor.White;

            return true;
        }

        private bool HasLegalMoves(PieceColor color)
        {
            var pieces = Board.GetPieces(color);
            bool legalMovesExist = false;

            foreach (var piece in pieces) 
            {
                var moves = GetLegalMoves(piece.position);
                if (!moves.Any()) continue;
                else legalMovesExist = true;
            }

            return legalMovesExist;
        }
    }
}
