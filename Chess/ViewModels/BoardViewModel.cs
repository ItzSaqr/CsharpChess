using Chess.Core;
using Chess.Game;
using Chess.Models;
using Chess.Pieces;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;
using System.Collections.ObjectModel;
using System.IO;

namespace Chess.ViewModels
{
    public enum GameSound
    {
        Select,       // выбрали фигуру
        Move,         // обычный ход
        Capture,      // взятие
        Promotion,    // превращение
        Check,        // шах
        Invalid,      // недопустимое действие
        GameEnd       // мат/пат/ничья
    }

    public enum GameMode
    {
        HumanVsHuman,
        HumanVsEngine   // движок играет за чёрных, человек — за белых
    }

    public class BoardViewModel : ReactiveObject, IDisposable
    {
        private readonly ChessGame Game;
        private readonly StockfishEngine? _engine;
        public ObservableCollection<SquareViewModel> Squares { get; }

        public ObservableCollection<string> MoveHistory { get; } = new();

        // подписи координат вокруг доски
        public IReadOnlyList<int> Ranks { get; } = Enumerable.Range(1, 8).Reverse().ToList();
        public IReadOnlyList<char> Files { get; } = "abcdefgh".ToList();

        private SquareViewModel? Selected;

        public PieceColor CurrentTurn => Game.CurrentTurn;
        public Interaction<string, Unit> NotifyGameEnd { get; } = new();
        public Interaction<string, Unit> NotifyInfo { get; } = new();

        public Interaction<Position, PieceType?> RequestPromotion { get; } = new();

        public bool _promotionPending;

        private bool _engineThinking;

        // индикатор "движок думает…"
        public bool IsEngineThinking
        {
            get => _engineThinking;
            private set => this.RaiseAndSetIfChanged(ref _engineThinking, value);
        }

        private string? _statusMessage;

        public string? StatusMessage
        {
            get => _statusMessage;
            set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
        }

        private readonly Subject<GameSound> _sounds = new();
        public IObservable<GameSound> Sounds => _sounds;

        public BoardViewModel(ChessGame game)
        {
            Game = game;
            Squares = new ObservableCollection<SquareViewModel>();

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Squares.Add(
                        new SquareViewModel(new Position(x, y))
                    );
                }
            }

            RefreshBoard();
        }

        // игра против движка. движок играет за чёрных
        public BoardViewModel(ChessGame game, StockfishEngine engine) : this(game)
        {
            _engine = engine;
            _engine.NewGame();
        }

        public void RefreshBoard()
        {
            foreach (var square in Squares)
            {
                var piece = Game.Board[square.Position].Piece;

                square.PieceImage = piece switch
                {
                    Pawn { Color: PieceColor.White } => "/Chess;component/Assets/images/white_pawn.png",
                    Pawn { Color: PieceColor.Black } => "/Chess;component/Assets/images/black_pawn.png",

                    Rook { Color: PieceColor.White } => "/Chess;component/Assets/images/white_rook.png",
                    Rook { Color: PieceColor.Black } => "/Chess;component/Assets/images/black_rook.png",

                    Knight { Color: PieceColor.White } => "/Chess;component/Assets/images/white_knight.png",
                    Knight { Color: PieceColor.Black } => "/Chess;component/Assets/images/black_knight.png",

                    Bishop { Color: PieceColor.White } => "/Chess;component/Assets/images/white_bishop.png",
                    Bishop { Color: PieceColor.Black } => "/Chess;component/Assets/images/black_bishop.png",

                    Queen { Color: PieceColor.White } => "/Chess;component/Assets/images/white_queen.png",
                    Queen { Color: PieceColor.Black } => "/Chess;component/Assets/images/black_queen.png",

                    King { Color: PieceColor.White } => "/Chess;component/Assets/images/white_king.png",
                    King { Color: PieceColor.Black } => "/Chess;component/Assets/images/black_king.png",

                    _ => null
                };
            }

            this.RaisePropertyChanged(nameof(CurrentTurn));
        }

        public void OnSquareClick(Position pos)
        {
            // пока ожидаем превращение или ход движка - игнорируем
            if (_promotionPending || _engineThinking) return;

            // если кликнули на подсвеченный - сделать ход
            if (Selected is not null && SquareAt(pos).IsHighlighted)
            {
                var from = Selected.Position;
                var piece = Game.Board[from].Piece;

                if (piece is Pawn && (pos.Y == 0 || pos.Y == 7))
                {
                    _promotionPending = true;
                    _ = CompletePromotionAsync(from, pos);
                    return;
                }

                // тип хода определяем до TryMakeMove, пока доска не изменилась
                bool isCapture = Game.Board[pos].Piece is not null ||
                                 (piece is Pawn && from.X != pos.X); // en passant

                if (Game.TryMakeMove(Selected.Position, pos))
                {
                    Selected = null;
                    ClearHighlights();
                    RefreshBoard();

                    if (Game.Board.IsInCheck(Game.CurrentTurn))
                        _sounds.OnNext(GameSound.Check);
                    else if (isCapture)
                        _sounds.OnNext(GameSound.Capture);
                    else
                        _sounds.OnNext(GameSound.Move);

                    MoveHistory.Add(ChessGame.ToUci(from, pos));
                    UpdateGameStatus();
                    MaybeStartEngineMove();
                }
                return;
            }
            ClearHighlights();

            // если кликнули на пустую или чужую фигуру - снять подсветку
            if (!pos.IsValid || Game.Board[pos].Piece is null)
            {
                Selected = null;
                return;
            }

            if (Game.Board[pos].Piece?.Color != Game.CurrentTurn)
            {
                Selected = null;
                _sounds.OnNext(GameSound.Invalid); // чужая фигура
                return;
            }

            // если кликнули на уже выбранную фигуру - убрать селект
            var toSelect = SquareAt(pos);
            if (toSelect == Selected)
            {
                Selected = null;
                return;
            }

            // если выбрали свою фигуру - подсветить возможные ходы
            _sounds.OnNext(GameSound.Select);
            Selected = toSelect;
            var toHighlight = Game.GetLegalMoves(pos);
            foreach (var square in toHighlight)
            {
                var vm = SquareAt(square);
                vm.IsHighlighted = true;
                vm.IsCaptureTarget = Game.Board[square].Piece is not null;
            }
        }

        public async Task CompletePromotionAsync(Position from, Position to)
        {
            try
            {
                var choice = await RequestPromotion.Handle(to);
                if (choice is null) return; // отмена — Selected и подсветка остаются, можно кликнуть снова

                if (Game.TryMakeMove(from, to, choice.Value))
                {
                    Selected = null;
                    ClearHighlights();
                    RefreshBoard();

                    if (Game.Board.IsInCheck(Game.CurrentTurn))
                        _sounds.OnNext(GameSound.Check);
                    else
                        _sounds.OnNext(GameSound.Promotion);

                    MoveHistory.Add(ChessGame.ToUci(from, to, choice.Value));
                    UpdateGameStatus();
                    MaybeStartEngineMove();
                }
            }
            finally
            {
                _promotionPending = false;
            }
        }

        // если включена игра против движка и ход за ним — запускаем его ход
        private void MaybeStartEngineMove()
        {
            if (_engine is not null && Game.CurrentTurn == PieceColor.Black)
            {
                IsEngineThinking = true;
                _ = MakeEngineMoveAsync();
            }
        }

        private async Task MakeEngineMoveAsync()
        {
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(400)); // задержка - "движок думает"
                var result = await _engine!.GetMoveWithScoreAsync(
                    Game.PositionCommand(),
                    Game.CurrentTurn == PieceColor.White);

                if (result.NoMoves)
                {
                    UpdateGameStatus(); // мат или пат — определится по текущей стороне
                    return;
                }

                // тип хода определяем до применения, пока доска не изменилась
                var to = Position.Parse(result.Uci[2..4]);
                bool isCapture = Game.Board[to].Piece is not null ||
                                 result.Uci[0] != result.Uci[2]; // en passant

                if (Game.TryMakeMove(result.Uci))
                {
                    RefreshBoard();

                    if (Game.Board.IsInCheck(Game.CurrentTurn))
                        _sounds.OnNext(GameSound.Check);
                    else if (result.Uci.Length == 5)
                        _sounds.OnNext(GameSound.Promotion);
                    else if (isCapture)
                        _sounds.OnNext(GameSound.Capture);
                    else
                        _sounds.OnNext(GameSound.Move);

                    MoveHistory.Add(result.Uci);
                    UpdateGameStatus();
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка движка: {ex.Message}";
            }
            finally
            {
                IsEngineThinking = false;
            }
        }

        private void UpdateGameStatus()
        {
            var sideToMove = Game.CurrentTurn; // после хода уже сменился
            if (Game.IsCheckmate(sideToMove))
            {
                _sounds.OnNext(GameSound.GameEnd);
                _ = NotifyGameEnd.Handle("Checkmate!");
            }
            else if (Game.IsStalemate(sideToMove))
            {
                _sounds.OnNext(GameSound.GameEnd);
                _ = NotifyGameEnd.Handle("Stalemate!");
            }
            else if (Game.IsFiftyMoveDraw())
            {
                _sounds.OnNext(GameSound.GameEnd);
                _ = NotifyGameEnd.Handle("50 move draw!");
            }
        }

        private SquareViewModel SquareAt(Position pos) => Squares[pos.Y * 8 + pos.X];

        // сохранение партии: первая строка — режим игры, вторая — список UCI-ходов
        public void SaveGame(string path)
        {
            var mode = _engine is null ? "hvh" : "hve";
            File.WriteAllText(path, $"mode {mode}\n{Game.ExportMoves()}");
        }

        // загрузка партии из файла; false — если файл не читается или содержит некорректные ходы
        // если режим из файла не совпадает с текущим — предупреждаем, но загружаем
        public bool LoadGame(string path)
        {
            string text;
            try
            {
                text = File.ReadAllText(path);
            }
            catch (IOException)
            {
                StatusMessage = "Не удалось прочитать файл";
                return false;
            }

            var lines = text.Split('\n', 2);
            var moves = text;
            GameMode? savedMode = null;

            // первая строка "mode hvh"/"mode hve" — необязательная (старые файлы — только ходы)
            if (lines.Length == 2 && lines[0].TrimStart().StartsWith("mode "))
            {
                savedMode = lines[0].Contains("hve") ? GameMode.HumanVsEngine : GameMode.HumanVsHuman;
                moves = lines[1];
            }

            if (!Game.ImportMoves(moves))
            {
                StatusMessage = "Файл содержит некорректную партию";
                return false;
            }

            var currentMode = _engine is null ? GameMode.HumanVsHuman : GameMode.HumanVsEngine;
            if (savedMode is not null && savedMode != currentMode)
            {
                _ = NotifyInfo.Handle(
                    $"Партия была сохранена в режиме \"{ModeName(savedMode.Value)}\", " +
                    $"текущий режим — \"{ModeName(currentMode)}\". Позиция загружена, продолжайте в текущем режиме.");
            }

            Selected = null;
            ClearHighlights();

            MoveHistory.Clear();
            foreach (var m in Game.MoveHistory) MoveHistory.Add(m);

            RefreshBoard();
            UpdateGameStatus();
            MaybeStartEngineMove(); // если ход чёрных в режиме против движка
            return true;
        }

        private static string ModeName(GameMode mode) =>
            mode == GameMode.HumanVsEngine ? "игрок против компьютера" : "игрок против игрока";

        private void ClearHighlights()
        {
            foreach (var square in Squares)
            {
                square.IsHighlighted = false;
                square.IsCaptureTarget = false;
            }
        }

        public void Dispose()
        {
            _sounds.OnCompleted();
            _engine?.Dispose();
        }
    }
}