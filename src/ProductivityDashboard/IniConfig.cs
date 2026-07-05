using System.Collections.Generic;
using System.IO;

namespace ProductivityDashboard
{
    public class IniConfig
    {
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

        public static IniConfig Load(string path)
        {
            var config = new IniConfig();
            if (!File.Exists(path)) return config;

            var section = "";
            foreach (var rawLine in File.ReadAllLines(path))
            {
                var line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith(";")) continue;
                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    section = line.Substring(1, line.Length - 2);
                    continue;
                }

                var index = line.IndexOf('=');
                if (index < 0) continue;
                var key = section + "." + line.Substring(0, index).Trim();
                var value = line.Substring(index + 1).Trim();
                config._values[key] = value;
            }

            return config;
        }

        public string Get(string section, string key, string fallback)
        {
            var composite = section + "." + key;
            return _values.ContainsKey(composite) ? _values[composite] : fallback;
        }
    }
}
