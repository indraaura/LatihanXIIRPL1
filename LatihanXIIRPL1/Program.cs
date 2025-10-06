using System;
using System.Windows.Forms;

namespace LatihanXIIRPL1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMenuUtama());
        }
    }
}
