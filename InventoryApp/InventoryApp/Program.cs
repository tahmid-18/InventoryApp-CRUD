using System;
using System.Windows.Forms;

namespace InventoryApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            // After logout the loop shows the Sign-In form again.
            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;

                    using (var main = new MainForm(login.Username))
                    {
                        Application.Run(main);
                        if (!main.LoggedOut) return;
                    }
                }
            }
        }
    }
}
