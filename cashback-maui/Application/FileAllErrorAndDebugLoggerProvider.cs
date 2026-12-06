using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;

namespace cashback_maui.Application
{
    internal class FileAllErrorAndDebugLoggerProvider : ILoggerProvider
    {
        private readonly string _filePath;

        public FileAllErrorAndDebugLoggerProvider(string filePath) => _filePath = filePath;

        public ILogger CreateLogger(string categoryName) => new FileAllErrorAndDebugLogger(_filePath);

        public void Dispose() { }

        private class FileAllErrorAndDebugLogger : ILogger
        {
            private readonly string _filePath;
            public FileAllErrorAndDebugLogger(string filePath) => _filePath = filePath;
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (exception == null && logLevel < LogLevel.Warning && logLevel != LogLevel.Debug) return;

                var message = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{logLevel}] {formatter(state, exception)}";
                if (exception != null) message += $"\n{exception}";

                File.AppendAllText(_filePath, message + "\n-------------------\n");
            }
        }
    }
}
