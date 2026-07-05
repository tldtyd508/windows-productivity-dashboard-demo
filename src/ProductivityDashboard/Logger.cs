using System;
using System.IO;

namespace ProductivityDashboard
{
    public class Logger
    {
        private readonly string _path;

        public Logger(string path)
        {
            _path = path;
        }

        public void Write(string message)
        {
            File.AppendAllText(_path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message + Environment.NewLine);
        }
    }
}
