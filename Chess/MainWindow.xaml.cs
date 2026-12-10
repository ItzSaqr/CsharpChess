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
            _vm.NotifyInfo.RegisterHandler(interaction =>
                MessageBox.Show(interaction.Input, "Загрузка", MessageBoxButton.OK, MessageBoxImage.Information));

            ModeSelectOverlay.Visibility = Visibility.Collapsed;
            GameButtonsPanel.Visibility = Visibility.Visible;
        }

        private void SaveGame_Click(object sender, RoutedEventArgs e)
        {
            if (_vm is null) return;

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Файлы партий (*.chess)|*.chess|Все файлы (*.*)|*.*",
                DefaultExt = ".chess"
            };

            if (dialog.ShowDialog() == true)
                _vm.SaveGame(dialog.FileName);
        }

        private void LoadGame_Click(object sender, RoutedEventArgs e)
        {
            if (_vm is null) return;

            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Файлы партий (*.chess)|*.chess|Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
                _vm.LoadGame(dialog.FileName);
        }

        protected override void OnClosed(EventArgs e)
        {
            _vm?.Dispose();
            base.OnClosed(e);
        }
    }
}
