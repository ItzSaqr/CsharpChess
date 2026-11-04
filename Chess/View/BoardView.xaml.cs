using Chess;
using Chess.Game;
using Chess.ViewModels;
using System.Windows.Controls;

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
    }
}
