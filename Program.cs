using System;
using System.Windows.Forms;
using LevelG.UI;

namespace LevelG
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new StartMenuForm());

        }
    }
}
