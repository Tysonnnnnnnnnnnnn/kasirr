using System;
using System.Windows.Forms;

namespace Kasir
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // aplikasi mulai dari Form2 (login)
            Application.Run(new Form2());
        }
    }
}
    