using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        private Timer mainTimer = new Timer();
        private Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            this.Opacity = 0;
            this.ShowInTaskbar = false;
            this.WindowState = FormWindowState.Minimized;

            mainTimer.Interval = 15000;
            mainTimer.Tick += (s, e) => ExecuteRandomEvent();
            mainTimer.Start();
        }

        private void ExecuteRandomEvent()
        {
            int action = rnd.Next(1, 11);

            switch (action)
            {
                case 1:
                    try
                    {
                        Type shellType = Type.GetTypeFromProgID("Shell.Application");
                        object shellObject = Activator.CreateInstance(shellType);
                        shellType.InvokeMember("MinimizeAll", System.Reflection.BindingFlags.InvokeMethod, null, shellObject, null);
                    }
                    catch { }
                    break;

                case 2:
                    Process.Start("explorer.exe", @"C:\Windows\System32");
                    break;

                case 3:
                    Cursor.Position = new Point(0, 0);
                    System.Media.SystemSounds.Hand.Play();
                    break;

                case 4:
                    try
                    {
                        string p = Path.Combine(Path.GetTempPath(), "log.txt");
                        File.WriteAllText(p, "System failure. Goodbye.");
                        Process.Start("notepad.exe", p);
                    }
                    catch { }
                    break;

                case 5:
                    Cursor.Position = new Point(rnd.Next(Screen.PrimaryScreen.Bounds.Width), rnd.Next(Screen.PrimaryScreen.Bounds.Height));
                    break;

                case 6:
                    try
                    {
                        Process.Start(new ProcessStartInfo("https://google.com") { UseShellExecute = true });
                    }
                    catch { }
                    break;

                case 7:
                    for (int i = 0; i < 3; i++) { Console.Beep(900, 150); System.Threading.Thread.Sleep(50); }
                    break;

                case 8:
                    Process.Start("calc.exe");
                    break;

                case 9:
                    MessageBox.Show("A critical error has occurred and the process must be terminated.", "System", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    break;

                case 10:
                    System.Media.SystemSounds.Exclamation.Play();
                    Cursor.Position = new Point(10, 10);
                    break;
            }
        }
    }
}
