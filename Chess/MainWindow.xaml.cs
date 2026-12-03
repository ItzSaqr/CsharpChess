using Chess.Game;
using Chess.Core;
using Chess.Models;
using Chess.Tests;
using System.Windows;
using System.Windows.Controls;
using Chess.View;
using Chess.ViewModels;

namespace Chess
{
    public partial class MainWindow : Window
    {
        private BoardViewModel? _vm;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ModeButton_Click(object sender, RoutedEventArgs e)
        {
            var game = new ChessGame();
            _vm = sender switch
            {
                _ when Equals(sender, HumanVsEngineButton) =>
                    new BoardViewModel(game, new StockfishEngine()),
                _ => new BoardViewModel(game) // человек против человека
            };

            DataContext = _vm;
            _vm.NotifyGameEnd.RegisterHandler(interaction => MessageBox.Show(interaction.Input));

            ModeSelectOverlay.Visibility = Visibility.Collapsed;
        }

        protected override void OnClosed(EventArgs e)
        {
            _vm?.Dispose();
            base.OnClosed(e);
        }
    }
}
