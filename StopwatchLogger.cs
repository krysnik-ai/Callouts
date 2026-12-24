using System;
using System.Diagnostics;
using System.IO;

namespace Eplan.EplAddIn.CalloutsT
{
    public class StopwatchLogger : IDisposable
    {
        #if DEBUG
            private readonly Stopwatch _stopwatch;
            private readonly string _label;
            private readonly string _logFile;

            public StopwatchLogger(string label, string logFile = @"C:\Temp\eplan_debug_log.txt")
            {
                _label = label;
                _logFile = logFile;
                _stopwatch = Stopwatch.StartNew();
            }

            public void Dispose()
            {
                _stopwatch.Stop();
                File.AppendAllText(_logFile, _label + ": " + _stopwatch.ElapsedMilliseconds + " мс" + Environment.NewLine);
            }
        #else
            public StopwatchLogger(string label, string logFile = "") { }
            public void Dispose() { }
        #endif
    }
}
