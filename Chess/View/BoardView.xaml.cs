using Chess.Core;
using Chess.Pieces;
using Chess.ViewModels;
using ReactiveUI;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Chess.View
{
    public partial class BoardView : UserControl
    {
        private TaskCompletionSource<PieceType?>? _promotionTcs;
        private IDisposable? _promotionHandler;
        private IDisposable? _soundsSubscription;
        private static readonly Dictionary<GameSound, string> _soundPaths = new()
        {
            [GameSound.Select] = SoundPath("Select.wav"),
            [GameSound.Move] = SoundPath("Move.wav"),
            [GameSound.Capture] = SoundPath("Capture.wav"),
            [GameSound.Promotion] = SoundPath("Promote.wav"),
            [GameSound.Check] = SoundPath("Check.wav"),
            [GameSound.Invalid] = SoundPath("Invalid.wav"),
            [GameSound.GameEnd] = SoundPath("GameEnd.wav")
        };

        private static string SoundPath(string fileName) =>
            Path.Combine(AppContext.BaseDirectory, "Assets", "sounds", fileName);

        [DllImport("winmm.dll")]
        private static extern int mciSendString(
            string command, StringBuilder? returnValue, int returnLength, IntPtr winHandle);

        private const int AliasesPerSound = 2;
        private static readonly Dictionary<GameSound, string[]> _aliases = new();
        private static readonly Dictionary<GameSound, int> _aliasRotation = new();

        static BoardView()
        {
            foreach (var (sound, path) in _soundPaths)
            {
                var aliases = new string[AliasesPerSound];
                for (int i = 0; i < AliasesPerSound; i++)
                {
                    aliases[i] = $"chess_{sound}_{i}";
                    mciSendString($"open \"{path}\" alias {aliases[i]}", null, 0, IntPtr.Zero);
                }
                _aliases[sound] = aliases;
            }
        }

        private static void PlaySound(GameSound sound)
        {
            if (!_aliases.TryGetValue(sound, out var aliases))
                return;

            int next = (_aliasRotation.TryGetValue(sound, out var i) ? i + 1 : 0) % aliases.Length;
            _aliasRotation[sound] = next;

            var alias = aliases[next];
            mciSendString($"seek {alias} to start", null, 0, IntPtr.Zero);
            mciSendString($"play {alias}", null, 0, IntPtr.Zero);
        }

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

                    _soundsSubscription = vm.Sounds.Subscribe(sound =>
                    {
                        try
                        {
                            PlaySound(sound);
                        }
                        catch { }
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
