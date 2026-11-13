using Chess.Game;
using Chess.Core;
using Chess.Tests;
using System.Windows;
using Chess.View;
using Chess.ViewModels;

namespace Chess
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //MessageBox.Show(ChessTests.RunAll());

            DataContext = new BoardViewModel(new ChessGame());
        }
    }
}