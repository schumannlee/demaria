using System;
using System.Windows.Forms;

namespace GestaoOS.UI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Iniciaremos com o FormPrincipal (que criaremos a seguir)
            Application.Run(new FormPrincipal());
        }
    }
}