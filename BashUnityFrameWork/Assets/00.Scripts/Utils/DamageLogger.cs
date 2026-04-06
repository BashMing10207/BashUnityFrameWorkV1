using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using UnityEngine;

namespace BashUnityFrameWork.Utils
{
    public static class DamageLogger
    {
        private static DamageLoggerSettings settings;
        private static string path => string.IsNullOrEmpty(settings?.LogFilePath) ? Path.Combine(Application.persistentDataPath, "damage_log.txt") : settings.LogFilePath;

        // buffered queue to reduce synchronous I/O pressure
        private static readonly ConcurrentQueue<string> queue = new ConcurrentQueue<string>();
        private static readonly SemaphoreSlim signal = new SemaphoreSlim(0);
        private static readonly CancellationTokenSource cts = new CancellationTokenSource();
        private static Task workerTask;

        static DamageLogger()
        {
            StartWorker();
            Application.quitting += () => { _ = ShutdownAsync().ConfigureAwait(false); };
        }

        private static void StartWorker()
        {
            if (workerTask != null) return;

            // attempt to load settings from Resources/DamageLoggerSettings
            if (settings == null)
            {
                try
                {
                    settings = Resources.Load<DamageLoggerSettings>("DamageLoggerSettings");
                }
                catch { settings = null; }
            }

            int flushInterval = settings?.FlushIntervalMs ?? 500;
            int batch = settings?.BatchSize ?? 64;
            int maxQueue = settings?.MaxQueueSize ?? 0;

            workerTask = Task.Run(async () =>
            {
                var token = cts.Token;
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        // wait for a signal or timeout
                        await Task.WhenAny(signal.WaitAsync(token), Task.Delay(flushInterval, token)).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }

                    await FlushOnceAsync(batch).ConfigureAwait(false);
                }

                // final flush
                await FlushAllAsync().ConfigureAwait(false);
            }, cts.Token);
        }

        private static async Task FlushOnceAsync(int batchSize)
        {
            try
            {
                if (queue.IsEmpty) return;

                var sb = new StringBuilder();
                for (int i = 0; i < batchSize; i++)
                {
                    if (!queue.TryDequeue(out var item)) break;
                    sb.AppendLine(item);
                }

                var outStr = sb.ToString();
                if (string.IsNullOrEmpty(outStr)) return;

                var dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                await File.AppendAllTextAsync(path, outStr).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"DamageLogger: failed to flush: {e.Message}");
            }
        }

        private static async Task FlushAllAsync()
        {
            try
            {
                var sb = new StringBuilder();
                while (queue.TryDequeue(out var item)) sb.AppendLine(item);
                var outStr = sb.ToString();
                if (string.IsNullOrEmpty(outStr)) return;
                var dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                await File.AppendAllTextAsync(path, outStr).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"DamageLogger: failed to flush all: {e.Message}");
            }
        }

        private static async Task ShutdownAsync()
        {
            try
            {
                cts.Cancel();
                signal.Release();
                if (workerTask != null) await workerTask.ConfigureAwait(false);
            }
            catch { }
        }

        public static void Enqueue(string line)
        {
            try
            {
                var entry = $"[{DateTime.UtcNow:O}] {line}";
                // enforce optional max queue size
                var maxQueue = settings?.MaxQueueSize ?? 0;
                if (maxQueue > 0 && queue.Count >= maxQueue)
                {
                    // drop oldest one to make room
                    queue.TryDequeue(out _);
                }
                queue.Enqueue(entry);
                signal.Release();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"DamageLogger: enqueue failed: {e.Message}");
            }
        }

        // Backwards-compatible: synchronous enqueue (will not await disk write)
        public static void LogDamage(string line)
        {
            Enqueue(line);
        }

        // Backwards-compatible async method that enqueues and optionally waits for flush
        public static Task LogDamageAsync(string line)
        {
            Enqueue(line);
            return Task.CompletedTask;
        }

        public static string GetLogPath() => path;

        // Public API to trigger an immediate flush and wait for completion
        public static Task FlushAsync()
        {
            return FlushAllAsync();
        }

        // Fire-and-forget flush (safe to call from editor UI)
        public static void FlushNow()
        {
            _ = Task.Run(async () => await FlushAllAsync().ConfigureAwait(false));
        }

        // Allow overriding settings at runtime (useful for tests)
        public static void SetSettings(DamageLoggerSettings s)
        {
            settings = s;
        }
    }
}
