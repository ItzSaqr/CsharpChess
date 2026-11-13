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

            var vm = new BoardViewModel(new ChessGame());
            DataContext = vm;
            vm.NotifyGameEnd.RegisterHandler(interaction => MessageBox.Show(interaction.Input));
        }
    }
}