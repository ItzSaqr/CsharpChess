using Chess;
using Chess.Game;
using Chess.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Chess.View
{
    public partial class BoardView : UserControl
    {
        public BoardView()
        {
            InitializeComponent();

            var game = new ChessGame();
            DataContext = new BoardViewModel(game);
        }

        private void Square_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border && border.DataContext is SquareViewModel square)
            {
                border.Background = Brushes.LightBlue;
            }
        }

        private void Square_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border && border.DataContext is SquareViewModel square)
            {
                border.Background = square.Background;
            }
        }
    }
}
