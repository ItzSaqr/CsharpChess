using Chess.Core;
using Chess.Game;
using Chess.Pieces;

namespace Chess.Tests
{
    public static class ChessTests // завайбкодил уж извините мне лень писать тесты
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
