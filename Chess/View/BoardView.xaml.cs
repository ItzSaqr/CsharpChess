using Chess.Core;
using Chess.Pieces;
using Chess.ViewModels;
using ReactiveUI;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Chess.View
{
    public partial class BoardView : UserControl
    {
        private TaskCompletionSource<PieceType?>? _promotionTcs;
        private IDisposable? _promotionHandler;

        public BoardView()
        {
            InitializeComponent();

            DataContextChanged += (_, e) =>
            {
                _promotionHandler?.Dispose();
                _promotionHandler = null;

                if (e.NewValue is BoardViewModel vm)
                {
                    _promotionHandler = vm.RequestPromotion.RegisterHandler(async interaction =>
                    {
                        var choice = await ShowPromotionMenuAsync(interaction.Input);
                        interaction.SetOutput(choice);
                    });
                }
            };
        }

        private void Square_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is SquareViewModel square)
            {
                ((BoardViewModel)DataContext).OnSquareClick(square.Position);
            }
        }

        private Task<PieceType?> ShowPromotionMenuAsync(Position where)
        {
            _promotionTcs = new TaskCompletionSource<PieceType?>();
            PromotionPopup.IsOpen = true;
            return _promotionTcs.Task;
        }

        private void PromotionChoice_Click(object sender, RoutedEventArgs e)
        {
            PromotionPopup.IsOpen = false;
            var choice = (sender as FrameworkElement)?.Tag switch
            {
                "q" => PieceType.Queen,
                "r" => PieceType.Rook,
                "b" => PieceType.Bishop,
                "n" => PieceType.Knight,
                _ => (PieceType?)null
            };
            _promotionTcs?.TrySetResult(choice);
        }
    }
}
