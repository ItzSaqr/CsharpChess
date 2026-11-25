using Chess.Core;
using Chess.Game;
using Chess.Pieces;
using ReactiveUI;
using System.Reactive;
using System.Collections.ObjectModel;

namespace Chess.ViewModels
{
    public class BoardViewModel : ReactiveObject
    {
        private readonly ChessGame Game;
        public ObservableCollection<SquareViewModel> Squares { get; }

        private SquareViewModel? Selected;


        public PieceColor CurrentTurn => Game.CurrentTurn;
        public Interaction<string, Unit> NotifyGameEnd { get; } = new();

        public Interaction<Position, PieceType?> RequestPromotion { get; } = new();

        public bool _promotionPending;

        private string? _statusMessage;

        public string? StatusMessage
        {
            get => _statusMessage;
            set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
        }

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
            // пока ожидаем превращение - игнорим
            if (_promotionPending) return;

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

                if (Game.TryMakeMove(Selected.Position, pos))
                {
                    Selected = null;
                    ClearHighlights();
                    RefreshBoard();
                    UpdateGameStatus();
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
                    UpdateGameStatus();
                }
            }
            finally
            {
                _promotionPending = false;
            }
        }

        private void UpdateGameStatus()
        {
            var sideToMove = Game.CurrentTurn; // после хода уже сменился
            if (Game.IsCheckmate(sideToMove))
                _ = NotifyGameEnd.Handle("Checkmate!");
            else if (Game.IsStalemate(sideToMove))
                _ = NotifyGameEnd.Handle("Stalemate!");
            else if (Game.IsFiftyMoveDraw())
                _ = NotifyGameEnd.Handle("50 move draw!");
        }

        private SquareViewModel SquareAt(Position pos) => Squares[pos.Y * 8 + pos.X];
        private void ClearHighlights()
        {
            foreach (var square in Squares)
            {
                square.IsHighlighted = false;
                square.IsCaptureTarget = false;
            }
        }
    }
}