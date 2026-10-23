using Chess.Core;
using Chess.Pieces;

namespace Chess.Board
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
        private readonly Square[,] squares = new Square[8,8];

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
    }
}
