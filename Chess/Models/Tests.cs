using Chess.Core;
using Chess.Game;
using Chess.Pieces;

namespace Chess.Tests
{
    public static class ChessTests
    {
        public static string RunAll()
        {
            var results = new List<string>();

            RunTest("Начальная расстановка: 32 фигуры", InitialPositionHas32Pieces, results);
            RunTest("Начальная расстановка: по 16 фигур каждого цвета", InitialPositionHas16PiecesPerSide, results);
            RunTest("Конь b1 имеет ходы a3 и c3", KnightHasExpectedOpeningMoves, results);
            RunTest("Ладья a1 заблокирована своей пешкой", InitialRookIsBlocked, results);
            RunTest("Пешка e2 может пойти на e3 и e4", PawnHasOneAndTwoSquareMoves, results);
            RunTest("Ход e2-e4 выполняется и передаёт ход чёрным", WhitePawnMoveWorks, results);
            RunTest("Нельзя сделать два белых хода подряд", CannotMoveOutOfTurn, results);
            RunTest("Нельзя переместить пешку e2 сразу на e5", PawnCannotJumpThreeSquares, results);
            RunTest("Взятие: пешка e2 снимает чёрную пешку на d3", PawnCapturesEnemyPawn, results);
            RunTest("Взятие: exd5 после ходов e2-e4 и d7-d5", PawnCapturesAfterOpening, results);
            RunTest("Нельзя взять фигуру своего цвета", CannotCaptureOwnPiece, results);
            RunTest("Шах: ход, не снимающий шах, отклоняется", CheckMustBeResolved, results);
            RunTest("Ходы белых не зависят от шаха чёрного короля", OpponentCheckDoesNotBlockCurrentMoves, results);
            RunTest("Учёный мат: IsCheckmate определяет мат", ScholarsMateIsCheckmate, results);

            int passed = 0;
            foreach (string result in results)
            {
                if (result.StartsWith("[PASS]"))
                    passed++;
            }

            return $"Результат: {passed}/{results.Count} тестов пройдено.\n\n"
                + string.Join("\n", results);
        }

        private static void RunTest(
            string name,
            Action test,
            List<string> results)
        {
            try
            {
                test();
                results.Add($"[PASS] {name}");
            }
            catch (Exception ex)
            {
                results.Add($"[FAIL] {name}\n       {ex.Message}");
            }
        }

        private static void InitialPositionHas32Pieces()
        {
            var game = new ChessGame();
            int count = CountPieces(game);

            Assert(count == 32, $"Ожидалось 32 фигуры, получено: {count}.");
        }

        private static void InitialPositionHas16PiecesPerSide()
        {
            var game = new ChessGame();
            int white = CountPieces(game, PieceColor.White);
            int black = CountPieces(game, PieceColor.Black);

            Assert(white == 16, $"Ожидалось 16 белых фигур, получено: {white}.");
            Assert(black == 16, $"Ожидалось 16 чёрных фигур, получено: {black}.");
        }

        private static void KnightHasExpectedOpeningMoves()
        {
            var game = new ChessGame();
            var moves = game.GetLegalMoves(Position.Parse("b1"));

            Assert(moves.Contains(Position.Parse("a3")),
                "В списке ходов коня отсутствует a3.");
            Assert(moves.Contains(Position.Parse("c3")),
                "В списке ходов коня отсутствует c3.");
            Assert(moves.Count == 2,
                $"В начале партии у коня b1 ожидалось 2 хода, получено: {moves.Count}.");
        }

        private static void InitialRookIsBlocked()
        {
            var game = new ChessGame();
            var moves = game.GetLegalMoves(Position.Parse("a1"));

            Assert(moves.Count == 0,
                $"Ладья a1 должна быть заблокирована пешкой; найдено ходов: {moves.Count}.");
        }

        private static void PawnHasOneAndTwoSquareMoves()
        {
            var game = new ChessGame();
            var moves = game.GetLegalMoves(Position.Parse("e2"));

            Assert(moves.Contains(Position.Parse("e3")),
                "В списке ходов пешки отсутствует e3.");
            Assert(moves.Contains(Position.Parse("e4")),
                "В списке ходов пешки отсутствует e4.");
        }

        private static void WhitePawnMoveWorks()
        {
            var game = new ChessGame();

            bool moved = game.TryMakeMove(
                Position.Parse("e2"),
                Position.Parse("e4"));

            Assert(moved, "TryMakeMove отклонил легальный ход e2-e4.");
            Assert(game.Board[Position.Parse("e2")].Piece is null,
                "Клетка e2 должна стать пустой.");
            Assert(game.Board[Position.Parse("e4")].Piece is Pawn,
                "На e4 должна находиться пешка.");
            Assert(game.CurrentTurn == PieceColor.Black,
                "После хода белых очередь должна перейти к чёрным.");
        }

        private static void CannotMoveOutOfTurn()
        {
            var game = new ChessGame();

            bool firstMove = game.TryMakeMove(
                Position.Parse("e2"),
                Position.Parse("e4"));

            Assert(firstMove, "Подготовительный ход e2-e4 не выполнился.");

            bool secondWhiteMove = game.TryMakeMove(
                Position.Parse("d2"),
                Position.Parse("d4"));

            Assert(!secondWhiteMove,
                "Игра разрешила белым сделать два хода подряд.");
            Assert(game.CurrentTurn == PieceColor.Black,
                "После отклонённого хода очередь должна остаться у чёрных.");
            Assert(game.Board[Position.Parse("d2")].Piece is Pawn,
                "После отклонённого хода пешка должна остаться на d2.");
        }

        private static void PawnCannotJumpThreeSquares()
        {
            var game = new ChessGame();

            bool moved = game.TryMakeMove(
                Position.Parse("e2"),
                Position.Parse("e5"));

            Assert(!moved, "Игра разрешила пешке пройти с e2 на e5.");
            Assert(game.Board[Position.Parse("e2")].Piece is Pawn,
                "После запрещённого хода пешка должна остаться на e2.");
            Assert(game.CurrentTurn == PieceColor.White,
                "После запрещённого хода очередь должна остаться у белых.");
        }

        private static void PawnCapturesEnemyPawn()
        {
            var game = new ChessGame();
            game.Board.PlacePiece(new Pawn(PieceColor.Black), Position.Parse("d3"));

            bool moved = game.TryMakeMove(
                Position.Parse("e2"),
                Position.Parse("d3"));

            Assert(moved, "TryMakeMove отклонил легальное взятие e2xd3.");
            Assert(game.Board[Position.Parse("e2")].Piece is null,
                "Клетка e2 должна стать пустой после взятия.");
            Assert(game.Board[Position.Parse("d3")].Piece is Pawn { Color: PieceColor.White },
                "На d3 должна находиться белая пешка.");
            Assert(CountPieces(game, PieceColor.Black) == 16,
                "После взятия дополнительной пешки у чёрных должно остаться 16 фигур.");
        }

        private static void PawnCapturesAfterOpening()
        {
            var game = new ChessGame();

            Assert(game.TryMakeMove(Position.Parse("e2"), Position.Parse("e4")),
                "Подготовительный ход e2-e4 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("d7"), Position.Parse("d5")),
                "Подготовительный ход d7-d5 не выполнился.");

            bool moved = game.TryMakeMove(
                Position.Parse("e4"),
                Position.Parse("d5"));

            Assert(moved, "TryMakeMove отклонил легальное взятие exd5.");
            Assert(game.Board[Position.Parse("d5")].Piece is Pawn { Color: PieceColor.White },
                "На d5 должна находиться белая пешка.");
            Assert(CountPieces(game, PieceColor.Black) == 15,
                "После взятия у чёрных должно остаться 15 фигур.");
        }

        private static void CannotCaptureOwnPiece()
        {
            var game = new ChessGame();

            bool moved = game.TryMakeMove(
                Position.Parse("e2"),
                Position.Parse("d2"));

            Assert(!moved, "Игра разрешила взять фигуру своего цвета.");
            Assert(game.Board[Position.Parse("e2")].Piece is Pawn,
                "Пешка должна остаться на e2.");
            Assert(game.Board[Position.Parse("d2")].Piece is Pawn { Color: PieceColor.White },
                "Пешка на d2 не должна быть снята.");

            bool threw = false;
            try
            {
                game.Board.MovePiece(Position.Parse("e2"), Position.Parse("d2"));
            }
            catch (ArgumentException)
            {
                threw = true;
            }

            Assert(threw,
                "MovePiece должен бросить ArgumentException при попытке взять свою фигуру.");
        }

        private static void CheckMustBeResolved()
        {
            var game = new ChessGame();

            // 1. e4 f5 2. Qh5+ — чёрный король под шахом по диагонали h5-e8
            Assert(game.TryMakeMove(Position.Parse("e2"), Position.Parse("e4")),
                "Подготовительный ход e2-e4 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("f7"), Position.Parse("f5")),
                "Подготовительный ход f7-f5 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("d1"), Position.Parse("h5")),
                "Ход Qh5+ не выполнился.");

            Assert(game.Board.IsInCheck(PieceColor.Black),
                "Чёрный король должен быть под шахом после Qh5+.");

            bool ignoredCheck = game.TryMakeMove(
                Position.Parse("b8"), Position.Parse("c6"));

            Assert(!ignoredCheck,
                "Ход конём, не снимающий шах, должен быть отклонён.");
            Assert(game.Board[Position.Parse("b8")].Piece is Knight,
                "Конь должен остаться на b8.");
            Assert(game.CurrentTurn == PieceColor.Black,
                "Очередь должна остаться у чёрных.");

            var kingMoves = game.GetLegalMoves(Position.Parse("e8"));

            Assert(kingMoves.Count == 0,
                "У короля нет клеток для отхода: все заняты своими фигурами или под боем.");

            Assert(game.TryMakeMove(Position.Parse("g7"), Position.Parse("g6")),
                "Блокирование шаха ходом g7-g6 должно быть разрешено.");
            Assert(!game.Board.IsInCheck(PieceColor.Black),
                "После блока диагонали шах должен быть снят.");
            Assert(game.CurrentTurn == PieceColor.White,
                "После ответа чёрных очередь должна перейти к белым.");
        }

        private static void OpponentCheckDoesNotBlockCurrentMoves()
        {
            var game = new ChessGame();

            Assert(game.TryMakeMove(Position.Parse("e2"), Position.Parse("e4")),
                "Подготовительный ход e2-e4 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("f7"), Position.Parse("f5")),
                "Подготовительный ход f7-f5 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("d1"), Position.Parse("h5")),
                "Ход Qh5+ не выполнился.");

            var pawnMoves = game.GetLegalMoves(Position.Parse("e4"));

            Assert(pawnMoves.Contains(Position.Parse("e5")),
                "Пешка e4 должна ходить на e5, даже когда под шахом соперник.");
        }

        private static void ScholarsMateIsCheckmate()
        {
            var game = new ChessGame();

            Assert(game.TryMakeMove(Position.Parse("e2"), Position.Parse("e4")),
                "1. e4 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("e7"), Position.Parse("e5")),
                "1... e5 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("d1"), Position.Parse("h5")),
                "2. Qh5 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("b8"), Position.Parse("c6")),
                "2... Nc6 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("f1"), Position.Parse("c4")),
                "3. Bc4 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("g8"), Position.Parse("f6")),
                "3... Nf6 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("h5"), Position.Parse("f7")),
                "4. Qxf7 не выполнился.");

            Assert(game.Board.IsInCheck(PieceColor.Black),
                "Чёрный король должен быть под шахом после Qxf7.");
            Assert(game.IsCheckmate(PieceColor.Black),
                "После Qxf7# чёрным должен быть объявлен мат.");
            Assert(!game.IsCheckmate(PieceColor.White),
                "Белые не могут быть объявлены матом в этой позиции.");
            Assert(!game.IsStalemate(PieceColor.Black),
                "Позиция мата не должна определяться как пат.");
        }

        private static int CountPieces(ChessGame game, PieceColor? color = null)
        {
            int count = 0;

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = game.Board[new Position(x, y)].Piece;

                    if (piece is null)
                        continue;

                    if (color is null || piece.Color == color.Value)
                        count++;
                }
            }

            return count;
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
