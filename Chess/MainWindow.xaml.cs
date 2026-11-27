using Chess.Game;
using Chess.Core;
using Chess.Models;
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
            //ChessGame chess = new ChessGame();
            //string fen = chess.FENOutput();
            //System.Diagnostics.Debug.WriteLine($"FEN: {fen}");

            var vm = new BoardViewModel(new ChessGame(), new StockfishEngine());
            DataContext = vm;
            vm.NotifyGameEnd.RegisterHandler(interaction => MessageBox.Show(interaction.Input));

            Closed += (_, _) => vm.Dispose();
        }
    }
}
