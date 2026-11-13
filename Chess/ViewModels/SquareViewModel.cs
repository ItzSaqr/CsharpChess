using ReactiveUI;
using System.Windows.Media;
using Chess.Core;

namespace Chess.ViewModels
{
    public class SquareViewModel : ReactiveObject
    {
        public Position Position { get; }

        public Brush Background { get; }

        private string? _pieceImage;
        public string? PieceImage
        {
            get => _pieceImage;
            set => this.RaiseAndSetIfChanged(
                ref _pieceImage, value);
        }

        private bool _isCaptureTarget;
        public bool IsCaptureTarget
        {
            get => _isCaptureTarget;
            set => this.RaiseAndSetIfChanged(
                ref _isCaptureTarget, value);
        }

        private bool _isHighlighted;
        public bool IsHighlighted
        {
            get => _isHighlighted;
            set => this.RaiseAndSetIfChanged(
                ref _isHighlighted, value);
        }

        public SquareViewModel(Position position)
        {
            Position = position;

            Background = (position.X + position.Y) % 2 == 0
                ? Brushes.Beige
                : Brushes.SaddleBrown;
        }
    }
}