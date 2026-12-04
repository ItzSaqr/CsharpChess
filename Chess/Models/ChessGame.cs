using Chess.Chessboard;
using Chess.Core;
using Chess.Models;
using Chess.Pieces;
using ReactiveUI.Primitives.Advanced;
using System.Runtime.CompilerServices;
using System.Text;

namespace Chess.Game
{
    public class ChessGame
    {
        public Board Board { get; private set; }

        public PieceColor CurrentTurn { get; private set; }
            = PieceColor.White;

        public int HalfmoveClock { get; private set; }
        public int FullmoveClock { get; private set; } = 1;

        // история ходов в UCI-формате ("e2e4", "e7e8q") для передачи движку
        public IReadOnlyList<string> MoveHistory => _moveHistory;
        private readonly List<string> _moveHistory = new();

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

        public bool IsFiftyMoveDraw()
        {
            return HalfmoveClock >= 100;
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

        public bool TryMakeMove(Position from, Position to, PieceType? promotion = null)
        {
            var piece = Board[from].Piece;

            if (piece is null || piece.Color != CurrentTurn)
                return false;

            if (promotion is not null &&
                (piece is not Pawn || (to.Y != 0 && to.Y != 7)))
                return false;

            if (!GetLegalMoves(from).Contains(to))
                return false;

            bool isEnPassant = piece is Pawn &&
                               from.X != to.X &&
                               !Board[to].IsOccupied;

            bool isPawnMove = piece is Pawn;
            bool isCapture = Board[to].Piece is not null || isEnPassant;

            Board.MovePiece(from, to);

            // взятие на проходе: убрать пешку, прошедшую мимо
            if (isEnPassant)
                Board[new Position(to.X, from.Y)].SetPiece(null);

            // превращение: заменить пешку на выбранную фигуру
            if (promotion is not null)
            {
                var color = piece.Color;
                Board[to].SetPiece(null);
                var promoted = Piece.CreatePiece(promotion.Value, color);
                promoted.HasMoved = true;
                Board.PlacePiece(promoted, to);
            }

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

            // обновляем счетчики
            HalfmoveClock = (isPawnMove || isCapture) ? 0 : HalfmoveClock + 1;
            if (CurrentTurn == PieceColor.White) FullmoveClock ++;

            // фиксируем ход в истории 
            // букву превращения берём из параметра
            _moveHistory.Add(from.ToString() + to.ToString() +
                (promotion is null ? "" : PromotionToUci(promotion.Value)));

            return true;
        }

        // применить ход из UCI-строки ("e2e4" или "e7e8q") для ходов движка
        public bool TryMakeMove(string uciMove)
        {
            if (uciMove.Length is not (4 or 5))
                throw new ArgumentException($"Некорректный UCI-ход: '{uciMove}'", nameof(uciMove));

            var from = Position.Parse(uciMove[..2]);
            var to = Position.Parse(uciMove[2..4]);
            PieceType? promotion = uciMove.Length == 5
                ? Piece.PromotionFromUci(uciMove[4])
                : null;

            return TryMakeMove(from, to, promotion);
        }


        public string PositionCommand() => _moveHistory.Count == 0
            ? "position startpos"
            : $"position startpos moves {string.Join(' ', _moveHistory)}";

        private static char PromotionToUci(PieceType type) => type switch
        {
            PieceType.Queen => 'q',
            PieceType.Rook => 'r',
            PieceType.Bishop => 'b',
            PieceType.Knight => 'n',
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        public static string ToUci(Position from, Position to, PieceType? promotion = null) =>
            from.ToString() + to.ToString() + (promotion is null ? "" : PromotionToUci(promotion.Value));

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

        public string FENOutput()
        {
            var output = new StringBuilder();

            for (int j = 0; j < 8; j++)
            {
                int emptyCount = 0;

                for (int i = 0; i < 8; i++)
                {
                    var piece = Board[new Position(i, j)].Piece;

                    if (piece is null)
                    {
                        emptyCount++;
                        continue;
                    }

                    if (emptyCount > 0)
                    {
                        output.Append(emptyCount);
                        emptyCount = 0;
                    }

                    char letter = piece switch
                    {
                        Rook => 'r',
                        Knight => 'n',
                        Bishop => 'b',
                        Queen => 'q',
                        King => 'k',
                        Pawn => 'p',
                        _ => '?'
                    };

                    output.Append(piece.Color == PieceColor.White
                        ? char.ToUpper(letter)
                        : letter);
                }

                if (emptyCount > 0)
                    output.Append(emptyCount);

                if (j != 7)
                    output.Append('/');
            }

            output.Append(' ');
            output.Append(CurrentTurn == PieceColor.White ? 'w' : 'b');

            // на e1 король, на h1 ладья, обе фигуры не ходили
            var king = Board[Position.Parse("e1")].Piece;
            var rook = Board[Position.Parse("h1")].Piece;
            bool WhiteShortCastleAvailable = king is King && !king.HasMoved && rook is Rook && !rook.HasMoved;

            // на e1 король, на a1 ладья, обе фигуры не ходили
            rook = Board[Position.Parse("a1")].Piece;
            bool WhiteLongCastleAvailable = king is King && !king.HasMoved && rook is Rook && !rook.HasMoved;

            // на e8 король, на h8 ладья, обе фигуры не ходили
            king = Board[Position.Parse("e8")].Piece;
            rook = Board[Position.Parse("h8")].Piece;
            bool BlackShortCastleAvailable = king is King && !king.HasMoved && rook is Rook && !rook.HasMoved;

            // на e8 король, на a8 ладья, обе фигуры не ходили
            rook = Board[Position.Parse("a8")].Piece;
            bool BlackLongCastleAvailable = king is King && !king.HasMoved && rook is Rook && !rook.HasMoved;

            output.Append(' ');
            bool anyCastling = WhiteShortCastleAvailable || WhiteLongCastleAvailable ||
                               BlackShortCastleAvailable || BlackLongCastleAvailable;
            if (!anyCastling) output.Append('-');
            if (WhiteShortCastleAvailable) output.Append('K');
            if (WhiteLongCastleAvailable) output.Append('Q');
            if (BlackShortCastleAvailable) output.Append('k');
            if (BlackLongCastleAvailable) output.Append('q');


            bool enPassant = false;
            Piece? pawn = null;
            if (Board.LastMove is { } last)
            {
                pawn = Board[last.To].Piece;
                if (pawn is Pawn && Math.Abs(last.To.Y - last.From.Y) == 2) enPassant = true;
            }
            output.Append(' ');
            if (enPassant && pawn is not null)
            {
                int behind = pawn.Color == PieceColor.Black ? -1 : 1; // пишется клетка позади пешки
                output.Append(new Position(pawn.Position.X, pawn.Position.Y + behind));
            }
            else output.Append('-');

            output.Append($" {HalfmoveClock} {FullmoveClock}");

            return output.ToString();
        }

        public string ExportMoves() => string.Join(' ', _moveHistory);

        // загрузка партии из строки UCI-ходов ("e2e4 e7e5 ...")
        // false — если строка содержит некорректный или недопустимый ход
        public bool ImportMoves(string moves)
        {
            Reset();

            foreach (var uci in moves.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                bool ok;
                try
                {
                    ok = TryMakeMove(uci);
                }
                catch (ArgumentException)
                {
                    ok = false;
                }

                if (!ok)
                {
                    Reset();
                    return false;
                }
            }

            return true;
        }

        // сброс к начальной позиции
        private void Reset()
        {
            Board = new Board();
            Board.SetupInitialState();
            CurrentTurn = PieceColor.White;
            HalfmoveClock = 0;
            FullmoveClock = 1;
            _moveHistory.Clear();
        }
    }
}
