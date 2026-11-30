
using System;
using System.IO;
using System.Text;

namespace Code.Core
{
    public static class BootTrace
    {
        private const long MaxBytes = 64 * 1024;
        private static string _path;
        private static long _size = -1;
        private static int _beatFrame;
        private static readonly object _lock = new object();

        public static string Path { get { return _path; } }

        private static int _safeMode = -1;
        public static bool SafeMode
        {
            get
            {
                if (_safeMode >= 0) return _safeMode == 1;
                try
                {
                    string dir = System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "GeneCultivation");
                    _safeMode = File.Exists(System.IO.Path.Combine(dir, "SAFE_MODE")) ? 1 : 0;
                }
                catch (Exception) { _safeMode = 0; }
                return _safeMode == 1;
            }
        }

        private static int _enabled = -1;

        public static bool Enabled
        {
            get
            {
                if (_enabled >= 0) return _enabled == 1;
                try
                {
                    string dir = System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "GeneCultivation");
                    _enabled = (File.Exists(System.IO.Path.Combine(dir, "DIAG")) || File.Exists(System.IO.Path.Combine(dir, "SAFE_MODE"))) ? 1 : 0;
                }
                catch (Exception) { _enabled = 0; }
                return _enabled == 1;
            }
        }

        public static void Step(string pTag)
        {
            if (!Enabled) return;
            Write("STEP " + pTag);
        }

        public static void Beat(string pTag)
        {
            if (!Enabled) return;
            _beatFrame++;
            if ((_beatFrame % 60) != 0) return;
            Write("BEAT " + pTag);
        }

        public static void Write(string pText)
        {
            if (!Enabled) return;
            lock (_lock)
            {
                try
                {
                    if (_path == null)
                    {
                        string dir = System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "GeneCultivation");
                        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                        _path = System.IO.Path.Combine(dir, "boot_trace.txt");
                    }
                    if (_size < 0)
                    {
                        var fi = new FileInfo(_path);
                        _size = fi.Exists ? fi.Length : 0;
                        if (_size > MaxBytes) { File.Delete(_path); _size = 0; }
                    }
                    string line = DateTime.Now.ToString("HH:mm:ss.fff") + "  " + pText + Environment.NewLine;
                    File.AppendAllText(_path, line, Encoding.UTF8);
                    _size += line.Length;
                }
                catch (Exception) { }
            }
        }
    }
}
