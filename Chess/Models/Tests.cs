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
            RunTest("Рокировка: белые короткая O-O выполняется", WhiteKingsideCastlingWorks, results);
            RunTest("Рокировка: белые длинная O-O-O выполняется", WhiteQueensideCastlingWorks, results);
            RunTest("Рокировка: чёрные короткая выполняется", BlackKingsideCastlingWorks, results);
            RunTest("Рокировка: невозможна при занятых полях", CastlingBlockedByPieces, results);
            RunTest("Рокировка: невозможна после хода короля", CastlingForbiddenAfterKingMoved, results);
            RunTest("Рокировка: запрещена через битое поле", CastlingThroughAttackedSquareForbidden, results);
            RunTest("Рокировка: запрещена под шахом", CastlingWhileInCheckForbidden, results);
            RunTest("Рокировка: невозможна после симуляции ходов", CastlingSurvivesLegalitySimulation, results);
            RunTest("En passant: взятие exd6 выполняется", EnPassantCaptureWorks, results);
            RunTest("En passant: нельзя взять через ход после двойного", EnPassantExpiresAfterOneMove, results);
            RunTest("En passant: запрещён при горизонтальной связке", EnPassantPinForbidden, results);
            RunTest("FEN: начальная позиция сериализуется корректно", InitialPositionFenIsCorrect, results);
            RunTest("FEN: поля обновляются после ходов", FenFieldsUpdateAfterMoves, results);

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

        private static void WhiteKingsideCastlingWorks()
        {
            var game = new ChessGame();
            ClearSquares(game, "f1", "g1");

            var moves = game.GetLegalMoves(Position.Parse("e1"));
            Assert(moves.Contains(Position.Parse("g1")),
                "Короткая рокировка e1-g1 должна быть в списке ходов короля.");

            Assert(game.TryMakeMove(Position.Parse("e1"), Position.Parse("g1")),
                "TryMakeMove отклонил короткую рокировку.");

            Assert(game.Board[Position.Parse("g1")].Piece is King { Color: PieceColor.White },
                "Король должен оказаться на g1.");
            Assert(game.Board[Position.Parse("f1")].Piece is Rook { Color: PieceColor.White },
                "Ладья должна оказаться на f1.");
            Assert(game.Board[Position.Parse("e1")].Piece is null &&
                   game.Board[Position.Parse("h1")].Piece is null,
                "Клетки e1 и h1 должны быть пустыми.");
        }

        private static void WhiteQueensideCastlingWorks()
        {
            var game = new ChessGame();
            ClearSquares(game, "b1", "c1", "d1");

            var moves = game.GetLegalMoves(Position.Parse("e1"));
            Assert(moves.Contains(Position.Parse("c1")),
                "Длинная рокировка e1-c1 должна быть в списке ходов короля.");

            Assert(game.TryMakeMove(Position.Parse("e1"), Position.Parse("c1")),
                "TryMakeMove отклонил длинную рокировку.");

            Assert(game.Board[Position.Parse("c1")].Piece is King { Color: PieceColor.White },
                "Король должен оказаться на c1.");
            Assert(game.Board[Position.Parse("d1")].Piece is Rook { Color: PieceColor.White },
                "Ладья должна оказаться на d1.");
        }

        private static void BlackKingsideCastlingWorks()
        {
            var game = new ChessGame();
            ClearSquares(game, "f8", "g8");

            Assert(game.TryMakeMove(Position.Parse("e2"), Position.Parse("e3")),
                "Подготовительный ход e2-e3 не выполнился.");

            var moves = game.GetLegalMoves(Position.Parse("e8"));
            Assert(moves.Contains(Position.Parse("g8")),
                "Короткая рокировка e8-g8 должна быть в списке ходов чёрного короля.");

            Assert(game.TryMakeMove(Position.Parse("e8"), Position.Parse("g8")),
                "TryMakeMove отклонил короткую рокировку чёрных.");

            Assert(game.Board[Position.Parse("g8")].Piece is King { Color: PieceColor.Black },
                "Чёрный король должен оказаться на g8.");
            Assert(game.Board[Position.Parse("f8")].Piece is Rook { Color: PieceColor.Black },
                "Чёрная ладья должна оказаться на f8.");
        }

        private static void CastlingBlockedByPieces()
        {
            var game = new ChessGame();

            var moves = game.GetLegalMoves(Position.Parse("e1"));
            Assert(!moves.Contains(Position.Parse("g1")),
                "Короткая рокировка должна быть недоступна, пока f1 и g1 заняты.");
            Assert(!moves.Contains(Position.Parse("c1")),
                "Длинная рокировка должна быть недоступна, пока b1, c1, d1 заняты.");
        }

        private static void CastlingForbiddenAfterKingMoved()
        {
            var game = new ChessGame();
            ClearSquares(game, "d1", "f1", "g1");

            Assert(game.TryMakeMove(Position.Parse("e1"), Position.Parse("d1")),
                "Ход короля e1-d1 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("e7"), Position.Parse("e6")),
                "Подготовительный ход e7-e6 не выполнился.");

            var moves = game.GetLegalMoves(Position.Parse("d1"));
            Assert(!moves.Contains(Position.Parse("f1")) &&
                   !moves.Contains(Position.Parse("c1")),
                "После хода короля рокировка должна быть невозможна.");
        }

        private static void CastlingThroughAttackedSquareForbidden()
        {
            var game = new ChessGame();
            ClearSquares(game, "f1", "g1", "f2");

            // Чёрная ладья на f7 бьёт f1 через пустую f-колонну
            game.Board[Position.Parse("f7")].SetPiece(null);
            game.Board.PlacePiece(new Rook(PieceColor.Black), Position.Parse("f7"));

            Assert(game.Board.IsSquareAttacked(Position.Parse("f1"), PieceColor.Black),
                "Поле f1 должно биться чёрной ладьёй.");

            var moves = game.GetLegalMoves(Position.Parse("e1"));
            Assert(!moves.Contains(Position.Parse("g1")),
                "Короткая рокировка запрещена через битое поле f1.");
        }

        private static void CastlingWhileInCheckForbidden()
        {
            var game = new ChessGame();
            ClearSquares(game, "d1", "f1", "g1", "e2");

            // Чёрная ладья на e4 даёт шах по e-линии
            game.Board.PlacePiece(new Rook(PieceColor.Black), Position.Parse("e4"));

            Assert(game.Board.IsInCheck(PieceColor.White),
                "Белый король должен быть под шахом.");

            var moves = game.GetLegalMoves(Position.Parse("e1"));
            Assert(!moves.Contains(Position.Parse("g1")),
                "Рокировка запрещена, пока король под шахом.");
        }

        private static void CastlingSurvivesLegalitySimulation()
        {
            var game = new ChessGame();
            ClearSquares(game, "f1", "g1");

            // Прогоняем легальность любого другого хода: симуляция не должна
            // испортить флаги короля/ладьи и "съесть" право на рокировку.
            game.GetLegalMoves(Position.Parse("d2"));

            var moves = game.GetLegalMoves(Position.Parse("e1"));
            Assert(moves.Contains(Position.Parse("g1")),
                "После симуляции проверки чужого хода рокировка должна остаться доступной.");
        }

        private static void EnPassantCaptureWorks()
        {
            var game = new ChessGame();

            Assert(game.TryMakeMove(Position.Parse("e2"), Position.Parse("e4")),
                "Подготовительный ход e2-e4 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("a7"), Position.Parse("a6")),
                "Подготовительный ход a7-a6 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("e4"), Position.Parse("e5")),
                "Подготовительный ход e4-e5 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("d7"), Position.Parse("d5")),
                "Двойной ход d7-d5 не выполнился.");

            var moves = game.GetLegalMoves(Position.Parse("e5"));
            Assert(moves.Contains(Position.Parse("d6")),
                "Взятие на проходе e5xd6 должно быть доступно после d7-d5.");

            Assert(game.TryMakeMove(Position.Parse("e5"), Position.Parse("d6")),
                "TryMakeMove отклонил взятие на проходе.");

            Assert(game.Board[Position.Parse("d6")].Piece is Pawn { Color: PieceColor.White },
                "Белая пешка должна оказаться на d6.");
            Assert(game.Board[Position.Parse("d5")].Piece is null,
                "Чёрная пешка с d5 должна быть снята.");
            Assert(game.Board[Position.Parse("e5")].Piece is null,
                "Клетка e5 должна стать пустой.");
            Assert(CountPieces(game, PieceColor.Black) == 15,
                "После взятия на проходе у чёрных должно остаться 15 фигур.");
        }

        private static void EnPassantExpiresAfterOneMove()
        {
            var game = new ChessGame();

            Assert(game.TryMakeMove(Position.Parse("e2"), Position.Parse("e4")),
                "Подготовительный ход e2-e4 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("a7"), Position.Parse("a6")),
                "Подготовительный ход a7-a6 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("e4"), Position.Parse("e5")),
                "Подготовительный ход e4-e5 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("d7"), Position.Parse("d5")),
                "Двойной ход d7-d5 не выполнился.");

            // белые ходят не взятием, чёрные отвечают — окно en passant закрывается
            Assert(game.TryMakeMove(Position.Parse("a2"), Position.Parse("a3")),
                "Промежуточный ход a2-a3 не выполнился.");
            Assert(game.TryMakeMove(Position.Parse("a6"), Position.Parse("a5")),
                "Промежуточный ход a6-a5 не выполнился.");

            var moves = game.GetLegalMoves(Position.Parse("e5"));
            Assert(!moves.Contains(Position.Parse("d6")),
                "Взятие на проходе недоступно, если после двойного хода прошёл ход.");
        }

        private static void EnPassantPinForbidden()
        {
            var game = new ChessGame();

            // Горизонтальная связка: чёрная ладья a5, белый король h5,
            // белая пешка g5, чёрная пешка f5 только что прошла f7-f5.
            ClearSquares(game, "a5", "g5", "h5", "f5", "f7", "e1");
            game.Board.PlacePiece(new Rook(PieceColor.Black), Position.Parse("a5"));
            game.Board.PlacePiece(new Pawn(PieceColor.White), Position.Parse("g5"));
            game.Board.PlacePiece(new King(PieceColor.White), Position.Parse("h5"));
            game.Board.PlacePiece(new Pawn(PieceColor.Black), Position.Parse("f5"));
            game.Board.LastMove = (Position.Parse("f7"), Position.Parse("f5"));

            var moves = game.GetLegalMoves(Position.Parse("g5"));
            Assert(!moves.Contains(Position.Parse("f6")),
                "Взятие на проходе запрещено, если снимает защиту короля от ладьи.");

            // связанная пешка при этом обычные ходы делать может
            Assert(moves.Contains(Position.Parse("g6")),
                "Связанная пешка должна иметь обычный ход g5-g6.");
        }

        private static void InitialPositionFenIsCorrect()
        {
            var game = new ChessGame();

            Assert(game.FENOutput() == "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1",
                $"Начальный FEN некорректен: {game.FENOutput()}");
        }

        private static void FenFieldsUpdateAfterMoves()
        {
            var game = new ChessGame();

            Assert(game.TryMakeMove(Position.Parse("e2"), Position.Parse("e4")),
                "Подготовительный ход e2-e4 не выполнился.");
            Assert(game.FENOutput().Contains(" b KQkq e3 0 1"),
                "После 1.e4 FEN должен содержать 'b KQkq e3 0 1'.");

            Assert(game.TryMakeMove(Position.Parse("g8"), Position.Parse("f6")),
                "Подготовительный ход Ng8-f6 не выполнился.");
            Assert(game.FENOutput().Contains(" w KQkq - 1 2"),
                "После 1...Nf6 FEN должен содержать 'w KQkq - 1 2' (ответ чёрных завершил первый ход).");

            Assert(game.TryMakeMove(Position.Parse("d2"), Position.Parse("d4")),
                "Ход d2-d4 не выполнился.");
            Assert(game.FENOutput().Contains(" b KQkq d3 0 2"),
                "После 2.d4 FEN должен содержать 'b KQkq d3 0 2' (номер хода 2 после хода белых).");
        }

        private static void ClearSquares(ChessGame game, params string[] squares)
        {
            foreach (var s in squares)
                game.Board[Position.Parse(s)].SetPiece(null);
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
