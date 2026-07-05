using System;
using System.Threading;
using System.Windows.Forms;

namespace ProductivityDashboard
{
    static class Program
    {
        private const string MutexName = "Global\\ProductivityDashboard.SingleInstance";

        [STAThread]
        static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show("Productivity Dashboard is already running.");
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }
    }
}
