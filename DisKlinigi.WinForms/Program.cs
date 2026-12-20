using System;
using System.Windows.Forms;
using DisKlinigi.WinForms.UI;

namespace DisKlinigi.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += delegate(object sender, System.Threading.ThreadExceptionEventArgs e)
            {
                LogCrash("ThreadException", e.Exception);

                MessageBox.Show(
                    "Beklenmeyen bir hata oluştu:\n\n" + e.Exception.Message,
                    "DisKlinigiDB",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
            {
                Exception exception = e.ExceptionObject as Exception;

                LogCrash("UnhandledException", exception);

                MessageBox.Show(
                    "Kritik hata:\n\n" + (exception == null ? "Bilinmeyen hata" : exception.Message),
                    "DisKlinigiDB",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            Application.Run(new MainForm());
        }

        private static void LogCrash(string source, Exception exception)
        {
            try
            {
                string path = System.IO.Path.Combine(
                    System.IO.Path.GetTempPath(),
                    "disklinigi-crash.log");

                System.IO.File.AppendAllText(
                    path,
                    "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + source + "\r\n" +
                    (exception == null ? "(null)" : exception.ToString()) + "\r\n\r\n");
            }
            catch
            {
            }
        }
    }
}
