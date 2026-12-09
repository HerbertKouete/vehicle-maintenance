using System;
using System.Windows.Forms;

namespace KueteMaintenanceApp
{
    internal static class KueteProgram
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new KueteMaintenanceForm());
        }
    }
}
