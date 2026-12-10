using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace Chess.Models
{
    /// <summary>
    /// Ход движка + оценка позиции. Оценка нормализована с точки зрения белых:
    /// положительное — белые лучше, отрицательное — чёрные.
    /// </summary>
    public record EngineMove(string Uci, int? Centipawns, int? MateIn)
    {
        /// <summary>Легальных ходов нет (мат или пат) — ход применять нельзя.</summary>
        public bool NoMoves => Uci is "(none)";
    }

    /// <summary>
    /// Обёртка над stockfish.exe: общение по UCI-протоколу через stdin/stdout.
    /// Один экземпляр на игру; запросы сериализуются, параллельных go быть не должно.
    /// </summary>
    public sealed class StockfishEngine : IDisposable
    {
        private readonly Process _process;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public StockfishEngine()
        {
            var exePath = Path.Combine(AppContext.BaseDirectory, "Assets", "engine", "stockfish.exe");
            if (!File.Exists(exePath))
                throw new FileNotFoundException("Stockfish не найден. Положите stockfish.exe в Assets/engine/", exePath);

            _process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = exePath,
                    UseShellExecute = false,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true,
                }
            };
            _process.Start();

            Send("uci");
            WaitFor("uciok");
            Send("isready");
            WaitFor("readyok");
        }

        /// <summary>
        /// Запустить поиск в заданной позиции.
        /// positionCommand — полная команда "position fen ..." или "position startpos moves ...".
        /// whiteToMove — чья сторона ходит в этой позиции (для нормализации оценки к белым).
        /// </summary>
        public async Task<EngineMove> GetMoveWithScoreAsync(
            string positionCommand, bool whiteToMove, int depth = 15, CancellationToken ct = default)
        {
            await _lock.WaitAsync(ct);
            try
            {
                Send(positionCommand);
                Send($"go depth {depth}");

                string? bestMove = null;
                int? cp = null;
                int? mate = null;

                // читаем непрерывно: движок шлёт info-строки, параллельно парсим score,
                // последняя info-строка перед bestmove содержит итоговую оценку
                while (await Task.Run(() => _process.StandardOutput.ReadLine(), ct) is { } line)
                {
                    if (line.Contains(" score "))
                        (cp, mate) = ParseScore(line);

                    if (line.StartsWith("bestmove", StringComparison.Ordinal))
                    {
                        var tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        bestMove = tokens.Length > 1 ? tokens[1] : "(none)";
                        break;
                    }
                }

                if (bestMove is null)
                    throw new InvalidOperationException("Stockfish завершил вывод без bestmove.");

                // score даётся со знаком стороны, которая ходит — приводим к белым
                if (!whiteToMove)
                {
                    cp = cp is null ? null : -cp;
                    mate = mate is null ? null : -mate;
                }

                return new EngineMove(bestMove, cp, mate);
            }
            finally
            {
                _lock.Release();
            }
        }

        public void NewGame()
        {
            Send("ucinewgame");
            Send("isready");
            WaitFor("readyok");
        }

        private void Send(string command) => _process.StandardInput.WriteLine(command);

        private void WaitFor(string token)
        {
            while (_process.StandardOutput.ReadLine() is { } line)
                if (line.StartsWith(token, StringComparison.Ordinal))
                    return;
            throw new InvalidOperationException($"Stockfish не ответил '{token}' и завершил вывод.");
        }

        private static (int? Cp, int? Mate) ParseScore(string infoLine)
        {
            var parts = infoLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int? cp = null;
            int? mate = null;

            for (int i = 0; i < parts.Length - 1; i++)
            {
                if (parts[i] == "cp" && int.TryParse(parts[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var c))
                    cp = c;
                else if (parts[i] == "mate" && int.TryParse(parts[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var m))
                    mate = m;
            }

            return (cp, mate);
        }

        public void Dispose()
        {
            try
            {
                Send("quit");
                _process.WaitForExit(1000);
                if (!_process.HasExited)
                    _process.Kill();
            }
            catch { /* процесс уже завершился */ }
            _process.Dispose();
        }
    }
}
