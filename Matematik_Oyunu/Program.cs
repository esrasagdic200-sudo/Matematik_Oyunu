using System;
using System.IO;
using System.Windows.Forms;

namespace MathGame
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            
            string startLevel = "1";


            try
            {
                string lastFile = "lastlevel.txt";
                if (File.Exists(lastFile))
                {
                    var txt = File.ReadAllText(lastFile).Trim();
                    if (!string.IsNullOrEmpty(txt))
                        startLevel = txt;
                }
            }
            catch
            {
                startLevel = "1";
            }

            if (args.Length == 2 && args[0].ToLower() == "open")
            {
                var arg = args[1].ToLower();
                if (arg == "all") startLevel = "5";
                else
                {
                    if (int.TryParse(arg, out int lv))
                    {
                        if (lv < 1) lv = 1;
                        if (lv > 5) lv = 5;
                        startLevel = lv.ToString();
                    }
                }
            }

            Application.Run(new MainForm(startLevel));
        }
    }
}
