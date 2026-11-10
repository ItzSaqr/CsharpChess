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

        private void Square_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is SquareViewModel square)
            {
                ((BoardViewModel)DataContext).OnSquareClick(square.Position);
            }
        }
    }
}
