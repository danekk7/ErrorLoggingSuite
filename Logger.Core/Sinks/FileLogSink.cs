using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Threading;
using Logger.Core.Abstractions;
using Logger.Core.Model;

namespace Logger.Core.Sinks
{
    public class FileLogSink : ILogSink, IDisposable
    {
        private readonly string _directory;
        private readonly string _fileNamePrefix;
        private readonly long _maxBytes;
        private readonly ILogFormatter _formatter;

        private readonly BlockingCollection<LogEvent> _queue = new BlockingCollection<LogEvent>(new ConcurrentQueue<LogEvent>());
        private readonly Thread _worker;
        private volatile bool _disposed;
        private StreamWriter _writer;
        private string _currentPath;

        public FileLogSink(string directory, string fileNamePrefix, long maxBytes, ILogFormatter formatter)
        {
            _directory = directory;
            _fileNamePrefix = fileNamePrefix;
            _maxBytes = maxBytes <= 0 ? 10 * 1024 * 1024 : maxBytes; // 10 MB по умолчанию
            _formatter = formatter;

            Directory.CreateDirectory(_directory);
            RollIfNeeded(forceNew: true);

            _worker = new Thread(Consume) { IsBackground = true, Name = "FileLogSink-Worker" };
            _worker.Start();
        }

        public void Emit(LogEvent evt)
        {
            if (_disposed) return;
            _queue.Add(evt);
        }

        public void Flush() => _writer?.Flush();

        private void Consume()
        {
            foreach (var evt in _queue.GetConsumingEnumerable())
            {
                try
                {
                    var json = _formatter.Format(evt);
                    _writer.WriteLine(json);

                    if (_writer.BaseStream.Length >= _maxBytes)
                        RollIfNeeded(forceNew: true);
                }
                catch
                {
                    // Ошибки записи логов не должны ронять приложение
                }
            }
        }

        private void RollIfNeeded(bool forceNew = false)
        {
            try
            {
                _writer?.Dispose();

                var stamp = DateTime.UtcNow.ToString("yyyyMMdd");
                var path = Path.Combine(_directory, $"{_fileNamePrefix}-{stamp}.log");

                if (forceNew && File.Exists(path))
                {
                    int i = 1;
                    while (File.Exists(Path.Combine(_directory, $"{_fileNamePrefix}-{stamp}.{i}.log")))
                        i++;

                    path = Path.Combine(_directory, $"{_fileNamePrefix}-{stamp}.{i}.log");
                }

                _currentPath = path;
                _writer = new StreamWriter(new FileStream(_currentPath, FileMode.Append, FileAccess.Write, FileShare.Read), Encoding.UTF8)
                {
                    AutoFlush = true
                };
            }
            catch
            {
                // Не даём упасть логгеру при ошибках открытия файла
            }
        }

        public void Dispose()
        {
            _disposed = true;
            _queue.CompleteAdding();
            try { _worker.Join(1000); } catch { }
            try { _writer?.Dispose(); } catch { }
        }
    }
}
