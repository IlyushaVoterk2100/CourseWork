using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace CourseWork
{
    public partial class main : Form
    {
        int levelNumber;
        List<GameLevel> levels = new List<GameLevel>();
        string path = @"words.xml";
        public main()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mainMenu.Visible = false;
            chooseLevel.Visible = true;
            XDocument words = XDocument.Load(path);
            foreach (XElement element in words.Root.Elements("LevelData"))
            {
                int levelNumber = Convert.ToInt16(element.Element("Level").Value);
                string baseWord = element.Element("BaseWord").Value;
                List<string> validWords = new List<string>();
                int counter = 0;
                foreach (XElement word in element.Elements("ValidWords").Elements("string"))
                {
                    validWords.Add(word.Value);
                    counter++;
                }
                int score = Convert.ToInt32(element.Element("Score").Value);
                Button levelButton = this.Controls.Find($"level{levelNumber}", true).FirstOrDefault() as Button;
                if ((score >= 3000) && (levelNumber != 25))
                {
                    levelButton.BackColor = Color.Lime;
                    Button nextButton = this.Controls.Find($"level{levelNumber + 1}", true).FirstOrDefault() as Button;
                    nextButton.Enabled = true;
                }
                GameLevel level = new GameLevel(levelNumber, baseWord, validWords, score);
                levels.Add(level);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            mainMenu.Visible = true;
            chooseLevel.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button30_Click(object sender, EventArgs e)
        {
            game.Visible = false;
            mainMenu.Visible = true;
        }

        private void CreateLevel(object sender, EventArgs e)
        {
            game.Controls.Clear();
            game.Visible = true;
            chooseLevel.Visible = false;
            Button cliked = (Button)sender;
            levelNumber = Convert.ToInt16(cliked.Text);
            

            Button next = new Button();
            next.Click += NextLevel;
            next.Text = "Следующий уровень";
            next.Enabled = false;
            if (levels[levelNumber - 1].Level == 25)
            {
                next.Visible = false;
            }
            next.Location = new Point(649, 16);
            next.Size = new Size(96, 58);
            game.Controls.Add(next);

            Button menu = new Button();
            menu.Click += button30_Click;
            menu.Text = "Меню";
            menu.Location = new Point(15, 16);
            menu.Size = new Size(72, 58);
            game.Controls.Add(menu);

            levels[levelNumber - 1].DrawLevel(game, next);
        }
        private void NextLevel(object sender, EventArgs e)
        {
            Button nextLevel = new Button();
            nextLevel.Text = $"{levels[levelNumber].Level}";
            CreateLevel(nextLevel, null);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задача: Составить как можно больше слов из букв заданного слова.\r\nМинимальная длина: Слово должно состоять минимум из трех букв.\r\nТипы слов: Разрешены только нарицательные существительные в именительном падеже и единственном числе. Если у слова нет единственного числа (например, \"ножницы\"), то разрешены и формы множественного числа.", "Правила игры",
                MessageBoxButtons.OK, MessageBoxIcon.Question);
        }
    }
}
