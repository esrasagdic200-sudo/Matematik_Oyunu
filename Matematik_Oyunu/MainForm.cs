using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MathGame
{
    public class MainForm : Form
    {
        private string startLevelFromProgram;
        private Label lblHeader;
        private Button btnStart;
        private Button btnScores;
        private Button btnExit;
        private Label lblInfo;

        public MainForm(string startLevel = "1")
        {
            startLevelFromProgram = string.IsNullOrEmpty(startLevel) ? "1" : startLevel;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Matematik Oyunu - Ana Menü";
            this.Size = new Size(600, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightSkyBlue;

            var tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(12)
            };
            for (int i = 0; i < 5; i++)
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            this.Controls.Add(tlp);

            lblHeader = new Label
            {
                Text = "4 Ýþlem Matematik Oyunu",
                Font = new Font("Comic Sans MS", 22, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            tlp.Controls.Add(lblHeader, 0, 0);

            btnStart = new Button
            {
                Text = "Oyuna Baþla",
                Font = new Font("Segoe UI", 14),
                Dock = DockStyle.Fill
            };
            btnStart.Click += BtnStart_Click;
            tlp.Controls.Add(btnStart, 0, 1);

            btnScores = new Button
            {
                Text = "Skor Listesi",
                Font = new Font("Segoe UI", 14),
                Dock = DockStyle.Fill
            };
            btnScores.Click += BtnScores_Click;
            tlp.Controls.Add(btnScores, 0, 2);

            btnExit = new Button
            {
                Text = "Çýkýþ",
                Font = new Font("Segoe UI", 14),
                Dock = DockStyle.Fill
            };
            btnExit.Click += (s, e) => Application.Exit();
            tlp.Controls.Add(btnExit, 0, 3);

            lblInfo = new Label
            {
                Text = $"Baþlangýç seviyesi: {startLevelFromProgram}. (Oyunu kapatýp açtýðýnda lastlevel.txt'den devam edilir.)",
                Font = new Font("Segoe UI", 9),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            tlp.Controls.Add(lblInfo, 0, 4);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
           
            string levelToStart = startLevelFromProgram;
            try
            {
                string last = "lastlevel.txt";
                if (File.Exists(last))
                {
                    var txt = File.ReadAllText(last).Trim();
                    if (!string.IsNullOrEmpty(txt)) levelToStart = txt;
                }
            }
            catch
            {
               
            }

            
            using (var gf = new GameForm(levelToStart))
            {
                gf.ShowDialog(this);
            }

            
            try
            {
                string last = "lastlevel.txt";
                if (File.Exists(last))
                {
                    var txt = File.ReadAllText(last).Trim();
                    if (!string.IsNullOrEmpty(txt))
                        lblInfo.Text = $"Son kaydedilen seviye: {txt}.";
                }
            }
            catch { }
        }

        private void BtnScores_Click(object sender, EventArgs e)
        {
            using (var hs = new HighScoresForm())
            {
                hs.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
