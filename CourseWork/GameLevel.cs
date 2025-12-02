using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Xml.Linq;

namespace CourseWork
{
    internal class GameLevel : Form
    {
        public int Level { get; set; }
        public string BaseWord { get; set; }
        public List<string> ValidWords { get; set; }
        public int Score {  get; set; } 

        //Объявления
        Label wordInput;
        Label hintCounter;
        Label wordCounter;
        Label score;
        Label levelName;
        Button backspace;
        Button clear;
        Button hintButton;
        Button next;
        Button checkButton;
        List<Button> letters = new List<Button>();
        List<List<Button>> wordsButton;
        int scoreCount;
        int wordsCount;
        int hintCount;
        int hintTotal = 5;
        string path = @"words.xml";

        


        public GameLevel(int level, string baseWord, List<string> validwords, int score)
        {
            Level = level;
            BaseWord = baseWord;
            ValidWords = validwords;
            Score = score;
        }
        public void DrawLevel(Panel panel, Button next)
        {
            this.next = next;
            if ((Score >= 3000) || (Level < 6))
            {
                next.Enabled = true;
            }
            scoreCount = 0;
            wordsCount = 0;
            hintCount = hintTotal;
            // Создание панелей
            Panel infoMenu = new Panel();
            infoMenu.Location = new Point(100, 0);
            infoMenu.Size = new Size(550, 90);
            Panel wordEditor = new Panel();
            wordEditor.Location = new Point(0, 383);
            wordEditor.Size = new Size(758, 120);
            Panel words = new Panel();
            words.Location = new Point(0, 90);
            words.Size = new Size(758, 290);

            //Создание кнопок
            backspace = new Button();
            backspace.Click += BackSpace;
            backspace.Size = new Size(50, 50);
            backspace.Location = new Point(609, 65);
            backspace.Text = "<<<";
            backspace.Enabled = false;
            wordEditor.Controls.Add(backspace);

            clear = new Button();
            clear.Click += CleanInput;
            clear.Size = new Size(80, 50);
            clear.Location = new Point(14, 65);
            clear.Text = "Очистить";
            clear.Enabled = false;
            wordEditor.Controls.Add(clear);

            int BaseWordLen = BaseWord.Length;
            for (int i = 0; i < BaseWordLen; i++)
            {
                Button letter = new Button();
                letter.Click += Letter_Click;
                letter.Size = new Size(50, 50);
                letter.Location = new Point((360 - 50 * BaseWordLen / 2) + 50 * i, 65);
                letter.Text = BaseWord[i].ToString();
                letter.TabStop = false;
                letters.Add(letter);
                wordEditor.Controls.Add(letter);
            }

            wordsButton = new List<List<Button>>();
            int xDef = 15;
            for (int j = 0; j < ValidWords.Count; j++)
            {
                List<Button> lettersButton = new List<Button>();
                int colGap = 15 + 55 * (j % 5);
                for (int let = 0; let < ValidWords[j].Length; let++)
                {

                    Button wordLetter = new Button();
                    wordLetter.Size = new Size(40, 40);
                    wordLetter.Location = new Point(xDef + 40 * let, colGap);
                    words.Controls.Add(wordLetter);
                    lettersButton.Add(wordLetter);
                }
                if ((j + 1) % 5 == 0)
                {
                    xDef += 250;
                }
                wordsButton.Add(lettersButton);
            }

            checkButton = new Button();
            checkButton.Click += Check_Click;
            checkButton.Size = new Size(96, 50);
            checkButton.Location = new Point(658, 65);
            checkButton.Text = "Проверить";
            wordEditor.Controls.Add(checkButton);

            Button hint = new Button();
            hint.Click += GetHint;
            hint.Text = "Подсказка";
            hint.Location = new Point(434, 16);
            hint.Size = new Size(92, 32);
            hintButton = hint;
            infoMenu.Controls.Add(hint);

            //Создание надписей
            wordInput = new Label();
            wordInput.TextAlign = ContentAlignment.TopCenter;
            wordInput.Text = $"";
            wordInput.Font = new Font("Microsoft Sans Serif", 16);
            wordInput.Location = new Point(245, 20);
            wordInput.Size = new Size(250, 32);
            wordEditor.Controls.Add(wordInput);

            score = new Label();
            score.Text = $"Ntcn";
            score.Font = new Font("Microsoft Sans Serif", 12);
            score.Location = new Point(22, 30);
            score.Size = new Size(125, 25);
            infoMenu.Controls.Add(score);

            levelName = new Label();
            levelName.Text = $"Уровень {Level}";
            levelName.Font = new Font("Microsoft Sans Serif", 16);
            levelName.Location = new Point(211, 11);
            levelName.Size = new Size(160, 32);
            infoMenu.Controls.Add(levelName);

            hintCounter = new Label();
            hintCounter.Text = $"";
            hintCounter.Font = new Font("Microsoft Sans Serif", 12);
            hintCounter.Location = new Point(461, 51);
            hintCounter.Size = new Size(40, 25);
            infoMenu.Controls.Add(hintCounter);

            wordCounter = new Label();
            wordCounter.Text = $"";
            wordCounter.Font = new Font("Microsoft Sans Serif", 12);
            wordCounter.Location = new Point(243, 54);
            wordCounter.Size = new Size(62, 25);
            infoMenu.Controls.Add(wordCounter);


            wordCounter.Text = $"{wordsCount}/{ValidWords.Count}";
            hintCounter.Text = $"{hintCount}/{hintTotal}";
            score.Text = $"Счет: {scoreCount}";

            panel.Controls.Add(infoMenu);
            panel.Controls.Add(wordEditor);
            panel.Controls.Add(words);
        }

        
        private void BackSpace(object sender, EventArgs e)
        {
            string lastChar = wordInput.Text.Substring(wordInput.Text.Length - 1);
            wordInput.Text = wordInput.Text.Substring(0, wordInput.Text.Length - 1);
            if (wordInput.Text.Length == 0)
            {
                backspace.Enabled = false;
                clear.Enabled = false;
            }
            foreach (Button letter in letters)
            {
                if (letter.Enabled == false && letter.Text.Equals(lastChar))
                {
                    letter.Enabled = true;
                    letter.BackColor = Color.White;
                    break;
                }
            }
        }

        private void CleanInput(object sender, EventArgs e)
        {
            wordInput.Text = "";
            foreach (Button letter in letters)
            {
                letter.Enabled = true;
                letter.BackColor = Color.White;
            }
            clear.Enabled = false;
            backspace.Enabled = false;
        }
        public void GetHint(object sender, EventArgs e)
        {
            hintCount--;
            hintCounter.Text = $"{hintCount}/{hintTotal}";
            if (hintCount == 0)
            {
                hintButton.Enabled = false;
            }
            Random rand = new Random();
            bool flag = true;
            int counter = 0;
            do
            {
                int word = rand.Next(0, wordsButton.Count);
                int letter = rand.Next(0, wordsButton[word].Count);
                if (wordsButton[word][letter].Text == "")
                {
                    string k = ValidWords[word][letter].ToString();
                    wordsButton[word][letter].Text = ValidWords[word][letter].ToString();
                    wordsButton[word][letter].Font = new Font("Microsoft Sans Serif", 14);
                    flag = false;
                }
                counter++;
            } while ((counter <= 300) && flag);
            if (flag)
            {
                for (int i = 0; i < wordsButton.Count; i++)
                {
                    for (int j = 0; j < wordsButton[i].Count; j++)
                    {
                        if (wordsButton[i][j].Text == "")
                        {
                            wordsButton[i][j].Text = ValidWords[i][j].ToString();
                            wordsButton[i][j].Font = new Font("Microsoft Sans Serif", 14);
                            break;
                        }
                    }
                }
            }
        }
        private void Letter_Click(object sender, EventArgs e)
        {
            Button letter = (Button)sender;
            wordInput.Text += letter.Text;
            letter.Enabled = false;
            letter.BackColor = Color.Silver;
            backspace.Enabled = true;
            clear.Enabled = true;
        }
        private void Check_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < ValidWords.Count; i++)
            {
                if (wordInput.Text.ToLower().Equals(ValidWords[i]))
                {
                    for (int j = 0; j < ValidWords[i].Length; j++)
                    {
                        wordsButton[i][j].Text = ValidWords[i][j].ToString();
                        wordsButton[i][j].Font = new Font("Microsoft Sans Serif", 14);
                        scoreCount += 100;

                    }
                    wordsCount += 1;
                    wordCounter.Text = $"{wordsCount}/{ValidWords.Count}";
                }
            }
            //Сброс поля ввода и использованных букв
            foreach (Button letter in letters)
            {
                letter.Enabled = true;
                letter.BackColor = Color.White;
            }
            wordInput.Text = "";
            backspace.Enabled = false;
            clear.Enabled = false;
            score.Text = $"Счет: {scoreCount}";
            //Запись очков в xml 
            XDocument words = XDocument.Load(path);
            foreach (XElement element in words.Root.Elements("LevelData"))
            {
                int levelNumber = Convert.ToInt16(element.Element("Level").Value);
                int score = Convert.ToInt32(element.Element("Score").Value);
                if ((levelNumber == Level) && (scoreCount > score))
                {
                    element.Element("Score").Value = scoreCount.ToString();
                    words.Save(path);
                }
            }

        }
    } 
}


