using Chess.Pieces;
using Chess.Chessboard;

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

        private bool HasLegalMoves(PieceColor color)
        {
            // Перебор фигур данного цвета.
            // Получение псевдолегальных ходов.
            // Проверка каждого хода на безопасность короля.

            throw new NotImplementedException();
        }
    }
}
