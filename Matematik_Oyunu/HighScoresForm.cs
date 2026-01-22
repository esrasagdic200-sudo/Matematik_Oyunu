using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MathGame
{
    public class HighScoresForm : Form
    {
        private ListBox listBox;
        private Button btnClear;
        private Button btnClose;

        private readonly string highscoresFile = "highscores.txt";

        public HighScoresForm()
        {
            InitializeComponents();
            LoadScores();
        }

        private void InitializeComponents()
        {
            this.Text = "Skor Listesi";
            this.Size = new Size(700, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;

            var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(8) };
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 85));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 7));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 8));
            this.Controls.Add(main);

            listBox = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 11) };
            main.Controls.Add(listBox, 0, 0);

            btnClear = new Button { Text = "Skorlarý Temizle", Dock = DockStyle.Fill, BackColor = Color.IndianRed, ForeColor = Color.White };
            btnClear.Click += BtnClear_Click;
            main.Controls.Add(btnClear, 0, 1);

            btnClose = new Button { Text = "Kapat", Dock = DockStyle.Fill };
            btnClose.Click += (s, e) => this.Close();
            main.Controls.Add(btnClose, 0, 2);
        }

        private void LoadScores()
        {
            listBox.Items.Clear();
            try
            {
                if (!File.Exists(highscoresFile))
                {
                    listBox.Items.Add("Henüz skor kaydý yok.");
                    return;
                }
                var lines = File.ReadAllLines(highscoresFile);
                if (lines.Length == 0)
                {
                    listBox.Items.Add("Henüz skor kaydý yok.");
                    return;
                }

                foreach (var line in lines.Reverse())
                    listBox.Items.Add(line);
            }
            catch (Exception ex)
            {
                listBox.Items.Add("Skorlar yüklenemedi: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(highscoresFile)) File.Delete(highscoresFile);
                LoadScores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Skor temizlenemedi: " + ex.Message);
            }
        }

        private void InitializeComponent()
        {
 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "HighScoresForm";
            this.Load += new System.EventHandler(this.HighScoresForm_Load);
            this.ResumeLayout(false);

        }

        private void HighScoresForm_Load(object sender, EventArgs e)
        {

        }
    }
}
