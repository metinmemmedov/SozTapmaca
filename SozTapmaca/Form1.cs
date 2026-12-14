using System;
using System.Globalization;
using System.Windows.Forms;

namespace SozTapmaca
{
    public partial class Form1 : Form
    {
        private readonly Random rgen = new Random();
        private readonly CultureInfo azCulture = new CultureInfo("az-AZ");

        private readonly string[] words =
        {
            "KİTAB", "QƏLƏM", "DƏNİZ", "ŞƏHƏR", "GÜNƏŞ",
            "ÇİÇƏK", "BULUD", "KÜLƏK", "YAĞIŞ", "BAHAR",
            "PAYIZ", "VƏTƏN", "SEVGİ", "XƏYAL", "DUYĞU",
            "DÜNYA", "İNSAN", "ZAMAN", "HƏYAT", "SƏHƏR",
            "AXŞAM", "ULDUZ", "BULAQ", "KÖRPÜ", "QAPAQ"
        };

        private Label[] letterLabels = Array.Empty<Label>();
        private string currentWord = string.Empty;
        private char letter;
        private int lives = 5;
        private const int maxLives = 5;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            letterLabels = new[] { label2, label3, label4, label5, label6 };
            StartNewGame();
        }

        private void StartNewGame()
        {
            int randomIndex = rgen.Next(words.Length);
            currentWord = words[randomIndex];
            lives = maxLives;
            label7.Text = $"Can: {lives}";

            foreach (Label lbl in letterLabels)
            {
                lbl.Text = "_";
            }

            maskedTextBox1.Clear();
            maskedTextBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void maskedTextBox1_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar))
            {
                e.KeyChar = char.ToUpper(e.KeyChar, azCulture);
            }
        }

        private void maskedTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button2_Click(sender, e);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input = maskedTextBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Hərf daxil edin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                maskedTextBox1.Focus();
                return;
            }

            letter = char.ToUpper(input[0], azCulture);

            if (currentWord.Contains(letter))
            {
                for (int i = 0; i < currentWord.Length && i < letterLabels.Length; i++)
                {
                    if (currentWord[i] == letter)
                    {
                        letterLabels[i].Text = letter.ToString();
                    }
                }

                if (IsWordGuessed())
                {
                    MessageBox.Show($"Təbriklər! Sözü tapdınız: {currentWord}", "Qələbə", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    StartNewGame();
                    return;
                }
            }
            else
            {
                lives--;
                label7.Text = $"Can: {lives}";

                if (lives <= 0)
                {
                    MessageBox.Show($"Uduzdunuz! Gizli söz: {currentWord}", "Oyun bitdi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    StartNewGame();
                    return;
                }

                MessageBox.Show($"Bu hərf sözdə yoxdur! Qalan can: {lives}", "Səhv hərf", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            maskedTextBox1.Clear();
            maskedTextBox1.Focus();
        }

        private bool IsWordGuessed()
        {
            foreach (Label lbl in letterLabels)
            {
                if (lbl.Text == "_")
                {
                    return false;
                }
            }
            return true;
        }
    }
}