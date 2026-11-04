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

        public SquareViewModel(Position position)
        {
            Position = position;

            Background = (position.X + position.Y) % 2 == 0
                ? Brushes.Beige
                : Brushes.SaddleBrown;
        }
    }
}