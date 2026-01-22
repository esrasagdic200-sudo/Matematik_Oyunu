using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MathGame
{
    public class GameForm : Form
    {
        
        private const int MaxLevel = 5;
        private const int BlocksPerLevel = 4;
        private const int QuestionsPerBlock = 5;
        private const int QuestionsPerLevel = BlocksPerLevel * QuestionsPerBlock; 

        
        private TableLayoutPanel mainLayout;
        private Label lblTitle;
        private Label lblTimer;
        private Label lblScore;
        private Label lblStars;
        private Button btnNextBlock;

        
        private int currentLevelInt;
        private string currentLevel;
        private List<Question> allQuestions;     
        private Queue<Question> questionQueue;  
        private List<Question> passedQueue;      
        private List<QuestionPanel> activePanels;
        private int totalCorrect;
        private int totalScore;
        private int timeLeft;

        private Timer gameTimer;
        private Random rnd = new Random();

        
        private readonly string highscoresFile = "highscores.txt";
        private readonly string lastLevelFile = "lastlevel.txt";

        public GameForm(string startLevel)
        {
           
            if (!int.TryParse(startLevel, out currentLevelInt)) currentLevelInt = 1;
            currentLevelInt = Math.Min(Math.Max(1, currentLevelInt), MaxLevel);
            currentLevel = currentLevelInt.ToString();

            InitializeComponents();

            PrepareLevel(currentLevelInt);
            LoadNextBlock();
            StartTimer();
        }

        private void InitializeComponents()
        {
            this.Text = $"Matematik Oyunu - Seviye {currentLevel}";
            this.Size = new Size(900, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.KeyPreview = true;
            this.Font = new Font("Segoe UI", 10);

            mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = QuestionsPerBlock + 4,
                Padding = new Padding(10)
            };
            for (int i = 0; i < mainLayout.RowCount; i++)
                mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / mainLayout.RowCount));
            this.Controls.Add(mainLayout);

            lblTitle = new Label
            {
                Text = $"4 İşlem Matematik Oyunu — Seviye {currentLevel}",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            mainLayout.Controls.Add(lblTitle, 0, 0);

            
            var info = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));

            lblTimer = new Label { Text = "Süre: 00", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
            lblScore = new Label { Text = "Puan: 0", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
            lblStars = new Label { Text = "☆☆☆", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Gold };

            info.Controls.Add(lblTimer, 0, 0);
            info.Controls.Add(lblScore, 1, 0);
            info.Controls.Add(lblStars, 2, 0);

            mainLayout.Controls.Add(info, 0, 1);


            for (int i = 0; i < QuestionsPerBlock; i++)
            {
                var p = new Panel { Dock = DockStyle.Fill };
                mainLayout.Controls.Add(p, 0, i + 2);
            }

            btnNextBlock = new Button
            {
                Text = "Sonraki Blok (Cevapları Kontrol Et)",
                Dock = DockStyle.Fill,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnNextBlock.Click += BtnNextBlock_Click;
            mainLayout.Controls.Add(btnNextBlock, 0, mainLayout.RowCount - 1);

            
            this.KeyDown += GameForm_KeyDown;
        }

        private void PrepareLevel(int level)
        {
            totalScore = 0;
            totalCorrect = 0;
            allQuestions = new List<Question>();
            passedQueue = new List<Question>();
            activePanels = new List<QuestionPanel>();

            
            int digits = Math.Min(1 + level, 4);
            for (int i = 0; i < QuestionsPerLevel; i++)
            {
                allQuestions.Add(GenerateRandomQuestion(digits, level));
            }

            
            allQuestions = allQuestions.OrderBy(x => rnd.Next()).ToList();
            questionQueue = new Queue<Question>(allQuestions);

           
            timeLeft = 60 + (level - 1) * 15;
            lblTimer.Text = $"Süre: {timeLeft}";
            UpdateScoreDisplay();
            UpdateStarsDisplay();
        }

        private Question GenerateRandomQuestion(int digits, int level)
        {
            int max = (int)Math.Pow(10, digits);
            int a = rnd.Next(1, Math.Max(2, max));
            int b = rnd.Next(1, Math.Max(2, max));
            var ops = new[] { '+', '-', '*', '/' };
            char op = ops[rnd.Next(ops.Length)];

            double ans;
            string text;
            switch (op)
            {
                case '+':
                    ans = a + b; text = $"{a} + {b} = ?"; break;
                case '-':
                    ans = a - b; text = $"{a} - {b} = ?"; break;
                case '*':
                    ans = a * b; text = $"{a} × {b} = ?"; break;
                case '/':
                    while (b == 0) b = rnd.Next(1, Math.Max(2, max));
                    ans = Math.Round((double)a / b, 2);
                    text = $"{a} ÷ {b} = ? (2 ondalık kabul edilir)"; break;
                default:
                    ans = a + b; text = $"{a} + {b} = ?"; break;
            }

            int points = 10 * currentLevelInt;
            return new Question(text, ans, points);
        }

        private void LoadNextBlock()
        {
            
            for (int r = 0; r < QuestionsPerBlock; r++)
            {
                var ctrl = mainLayout.GetControlFromPosition(0, 2 + r);
                if (ctrl != null)
                {
                    mainLayout.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }

            activePanels.Clear();

            
            for (int i = 0; i < QuestionsPerBlock; i++)
            {
                if (questionQueue.Count == 0)
                {
                    if (passedQueue.Any())
                    {
                        foreach (var pq in passedQueue) questionQueue.Enqueue(pq);
                        passedQueue.Clear();
                    }
                    else
                    {
                        EndLevel();
                        return;
                    }
                }

                var q = questionQueue.Dequeue();
                var qp = new QuestionPanel(q);
                qp.PassRequested += Qp_PassRequested;
                activePanels.Add(qp);
                mainLayout.Controls.Add(qp.Panel, 0, 2 + i);
            }
        }

        private void Qp_PassRequested(object sender, Question q)
        {
            if (q == null) return;
            q.PassCount++;
            var panel = activePanels.FirstOrDefault(p => p.QuestionRef == q);
            if (panel != null)
            {
                panel.DisableForPass();
            }

            if (q.PassCount >= 2)
            {
                q.Attempted = true; 
            }
            else
            {
                passedQueue.Add(q);
            }

            if (activePanels.All(p => p.IsDisabled))
            {
                foreach (var pq in passedQueue) questionQueue.Enqueue(pq);
                passedQueue.Clear();
                LoadNextBlock();
            }
        }

        private void BtnNextBlock_Click(object sender, EventArgs e)
        {
            CheckAnswersForActivePanels();

            foreach (var pq in passedQueue) questionQueue.Enqueue(pq);
            passedQueue.Clear();

            if (questionQueue.Count == 0)
            {
                EndLevel();
            }
            else
            {
                LoadNextBlock();
            }
        }

        private void CheckAnswersForActivePanels()
        {
            foreach (var qp in activePanels)
            {
                if (qp.IsDisabled) continue; 

                var q = qp.QuestionRef;
                string txt = qp.InputBox.Text.Trim();
                if (string.IsNullOrEmpty(txt))
                {
                    qp.MarkIncorrect();
                    q.Attempted = true;
                    continue;
                }

                if (double.TryParse(txt, out double userAnswer))
                {
                    if (Math.Abs(userAnswer - q.Answer) < 0.02)
                    {
                        if (!q.Answered)
                        {
                            q.Answered = true;
                            q.Attempted = true;
                            totalCorrect++;
                            totalScore += q.Points;
                            qp.MarkCorrect();
                        }
                        else
                        {
                            qp.MarkCorrect();
                        }
                    }
                    else
                    {
                        q.Attempted = true;
                        qp.MarkIncorrect();
                    }
                }
                else
                {
                    q.Attempted = true;
                    qp.MarkIncorrect();
                }
            }

            UpdateScoreDisplay();
            UpdateStarsDisplay();
        }

        private void EndLevel()
        {
            gameTimer?.Stop();


            CheckAnswersForActivePanels();

            int correct = allQuestions.Count(q => q.Answered);
            int stars = 0;
            if (correct >= 11 && correct <= 15) stars = 1;
            else if (correct >= 16 && correct <= 18) stars = 2;
            else if (correct >= 19) stars = 3;

            string starDisplay = new string('★', stars) + new string('☆', 3 - stars);

            MessageBox.Show($"Seviye {currentLevel} tamamlandı!\nDoğru: {correct}/{QuestionsPerLevel}\nYıldız: {starDisplay}\nPuan: {totalScore}", "Seviye Sonu");

            SaveScoreToFile(totalScore, stars);

            
            int nextLevel = currentLevelInt;
            if (correct >= 11 && currentLevelInt < MaxLevel) nextLevel = currentLevelInt + 1;
            File.WriteAllText(lastLevelFile, nextLevel.ToString());

            
            this.Close();
        }

        private void StartTimer()
        {
            gameTimer = new Timer { Interval = 1000 };
            gameTimer.Tick += (s, e) =>
            {
                timeLeft--;
                lblTimer.Text = $"Süre: {timeLeft}";
                if (timeLeft <= 0)
                {
                    gameTimer.Stop();
                    MessageBox.Show("Süre doldu. Seviye sonlandırılıyor.");
                    EndLevel();
                }
            };
            gameTimer.Start();
        }

        private void UpdateScoreDisplay()
        {
            lblScore.Text = $"Puan: {totalScore}";
        }

        private void UpdateStarsDisplay()
        {
            int correct = allQuestions.Count(q => q.Answered);
            int stars = 0;
            if (correct >= 11 && correct <= 15) stars = 1;
            else if (correct >= 16 && correct <= 18) stars = 2;
            else if (correct >= 19) stars = 3;
            lblStars.Text = new string('★', stars) + new string('☆', 3 - stars);
        }

        private void SaveScoreToFile(int score, int stars)
        {
            try
            {
                string starDisplay = new string('★', stars) + new string('☆', 3 - stars);
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | Seviye {currentLevel} | Puan: {score} | Yıldız: {starDisplay}";
                File.AppendAllLines(highscoresFile, new[] { line });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Skor kaydedilemedi: " + ex.Message);
            }
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl+H hilesi: +50 puan ve all-level unlocked
            if (e.Control && e.KeyCode == Keys.H)
            {
                totalScore += 50;
                File.WriteAllText(lastLevelFile, MaxLevel.ToString());
                UpdateScoreDisplay();
                MessageBox.Show("Hile aktif: +50 puan ve tüm seviyeler açıldı!");
            }
        }

        #region Nested classes
        private class Question
        {
            public string Text { get; }
            public double Answer { get; }
            public int Points { get; }
            public int PassCount { get; set; }
            public bool Answered { get; set; }
            public bool Attempted { get; set; }

            public Question(string text, double answer, int points)
            {
                Text = text;
                Answer = answer;
                Points = points;
                PassCount = 0;
                Answered = false;
                Attempted = false;
            }
        }

        private class QuestionPanel
        {
            public Panel Panel { get; }
            public TextBox InputBox { get; }
            public Button PassButton { get; }
            public Question QuestionRef { get; }
            public bool IsDisabled { get; private set; }

            public string AnswerText => InputBox.Text;
            public event EventHandler<Question> PassRequested;

            public QuestionPanel(Question q)
            {
                QuestionRef = q;
                Panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };

                var label = new Label { Text = q.Text, AutoSize = false, Width = 500, Font = new Font("Segoe UI", 11), TextAlign = ContentAlignment.MiddleLeft };
                InputBox = new TextBox { Width = 120, Font = new Font("Segoe UI", 11) };
                PassButton = new Button { Text = "PAS", Width = 70, BackColor = Color.LightGray };

                PassButton.Click += (s, e) => PassRequested?.Invoke(this, q);

                var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
                flow.Controls.Add(label);
                flow.Controls.Add(InputBox);
                flow.Controls.Add(PassButton);
                Panel.Controls.Add(flow);
            }

            public void DisableForPass()
            {
                IsDisabled = true;
                InputBox.Enabled = false;
                PassButton.Enabled = false;
                Panel.BackColor = Color.LightYellow;
            }

            public void MarkCorrect()
            {
                IsDisabled = true;
                InputBox.BackColor = Color.LightGreen;
                InputBox.Enabled = false;
                PassButton.Enabled = false;
                Panel.BackColor = Color.White;
            }

            public void MarkIncorrect()
            {
                IsDisabled = true;
                InputBox.BackColor = Color.LightCoral;
                InputBox.Enabled = false;
                PassButton.Enabled = false;
                Panel.BackColor = Color.White;
            }
        }
        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "GameForm";
            this.Load += new System.EventHandler(this.GameForm_Load);
            this.ResumeLayout(false);

        }

        private void GameForm_Load(object sender, EventArgs e)
        {

        }
    }
}
