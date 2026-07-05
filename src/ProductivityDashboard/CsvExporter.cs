using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProductivityDashboard
{
    public static class CsvExporter
    {
        public static string Export(string path, IEnumerable<TaskItem> items)
        {
            var builder = new StringBuilder();
            builder.AppendLine("Title,Priority,CreatedAt,Status");

            foreach (var item in items)
            {
                builder.Append(Escape(item.Title)).Append(",");
                builder.Append(Escape(item.Priority)).Append(",");
                builder.Append(Escape(item.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"))).Append(",");
                builder.AppendLine(Escape(item.IsDone ? "Done" : "Open"));
            }

            File.WriteAllText(path, builder.ToString(), Encoding.UTF8);
            return Path.GetFullPath(path);
        }

        private static string Escape(string value)
        {
            if (value == null) return "";
            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
