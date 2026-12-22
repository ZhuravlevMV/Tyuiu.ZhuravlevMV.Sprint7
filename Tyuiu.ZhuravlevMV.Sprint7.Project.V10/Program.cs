using System;
using System.Windows.Forms;

namespace Tyuiu.ZhuravlevMV.Sprint7.Project.V10
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain_ZMV());
        }
    }
}
