using System;
using System.Windows.Forms;

namespace AIGames1_Puzzle
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new PuzzleForm());
        }
    }
}
