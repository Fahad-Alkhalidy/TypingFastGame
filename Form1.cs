using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TypingFastGame
{
    public partial class Form1 : Form
    {
        private int level = 1;
        private int numOfTicks = 0;
        private int maxNumOfTicks;
        private string[] lvl1 = {"cat", "dog", "car", "bed", "sad", "man", "ram", "tag", "red", "fun"};
        private string[] lvl2 = {"junk", "cafe", "card", "cake", "deal", "dart", "evil", "jail", "jump", "hall"};
        private string[] lvl3 = {"apple", "angel", "chair", "cheap", "dress", "dream", "drink", "house", "zebra", "messi"};
        private string[] lvl4 = {"Dozen", "Eaten", "Faint", "Brain", "Train", "Curve", "Tower", "Mouse", "Board", "Camel"};
        private string[] lvl5 = {"Carpet", "Record", "Energy", "Player", "Middle", "Zigzag", "Street", "Figure", "Assess", "Extend"};
        private string[] lvl6 = {"Outlook", "Parking", "Passage", "Vehicle", "Unknown", "Mineral", "Mission", "Succeed", "Phoenix", "Perhaps"};
        private string[] lvl7 = {"Language", "Occasion", "Pregnant", "Presence", "Inherent", "Leverage", "Magazine", "Unlikely", "Sympathy", "Pipline" };
        private string[] lvl8 = {"Liquidize", "Jiujutsus", "Enzymatic", "Vacancies", "Earliness", "Oxygenize", "Jellyfish", "squizzing", "Quizzical", "Frequency"};
        private string[] lvl9 = {"Discussion", "Distribute", "Especially", "Journalize", "Knighthood", "Absorbable", "Appearence", "Axiomatize", "Asexualize", "Doxography" };
        private string[] lvl10 = { "Zincographer", "Vociferation", "Sustentation", "Radiographic", "Ultramontane", "Salification", "Propoxyphene","Synclinorial", "Sustentative", "Voluntaryism" };
        private string[] lvlMaster = {"Extinguishable", "Quantification", "Hypothetically", "Effortlessness", "Electrocoating", "Biodegradation", "knickerbockers", "Photosynthesis", "Detoxification", "Discrimination"};
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnStart.Select();
        }

        void SpecifyPlayerLevel()
        {
            level++;
            if (level == 2)
            {
                lblLevel2.BackColor = Color.Green;
            }
            else if (level == 3)
            {
                lblLevel3.BackColor = Color.Green;
            }
            else if (level == 4)
            {
                lblLevel4.BackColor = Color.Green;
            }
            else if (level == 5)
            {
                lblLevel5.BackColor = Color.Green;
            }
            else if (level == 6)
            {
                lblLevel6.BackColor = Color.Green;
            }
            else if (level == 7)
            {
                lblLevel7.BackColor = Color.Green;
            }
            else if (level == 8)
            {
                lblLevel8.BackColor = Color.Green;
            }
            else if (level == 9)
            {
                lblLevel9.BackColor = Color.Green;
            }
            else if (level == 10)
            {
                lblLevel10.BackColor = Color.Green;
            }
            else //Level Master
            {
                lblMasterLevel.BackColor = Color.Green;
            }
            StartGame();
        }
        void StartGame()
        {
            controlButtons();
            SpecifyNumOfSeconds();
            DisplayOnUI(generateAWord());
            theTimer.Start();
        }
        void controlButtons()
        {
            //Control All Buttons Except Next
                btnStart.Enabled = false;
                btnRestartLevel.Enabled = true;
                btnRestartGame.Enabled = true;
                 btnSubmitAnswer.Enabled = true;
            if(level != 1)
            {
                btnPreviousLevel.Enabled = true;
            }
        }
        void SpecifyNumOfSeconds()
        {
            if(level == 1 || level == 2 || level == 3)
            {
                maxNumOfTicks = 10;
                lblMotivation.Text = "You have 10 Seconds :)";
            }
            else if(level == 4 || level == 5 || level == 6)
            {
                maxNumOfTicks = 8;
                lblMotivation.Text = "You have 8 Seconds :)";
            }
            else if(level == 7 || level == 8 || level == 9)
            {
                maxNumOfTicks = 5;
                lblMotivation.Text = "You have 5 Seconds :)";
            }
            else if(level == 10)
            {
                maxNumOfTicks = 3;
                lblMotivation.Text = "You have 3 Seconds :)";
            }
            else
            {
                maxNumOfTicks = 1;
                lblMotivation.Text = "You have 1 Second :)";
            }
        }
        string generateAWord()
        {
            Random rnd = new Random();
            int chosenIndexForTheWord = rnd.Next(0, 9);
            string generatedWord;
            if (level == 1)
            {
                generatedWord = lvl1[chosenIndexForTheWord];
            }
            else if (level == 2)
            {
                generatedWord = lvl2[chosenIndexForTheWord];
            } else if (level == 3)
            {
                generatedWord = lvl3[chosenIndexForTheWord];
            }
            else if (level == 4)
            {
                generatedWord = lvl4[chosenIndexForTheWord];
            }
            else if (level == 5)
            {
                generatedWord = lvl5[chosenIndexForTheWord];
            }
            else if (level == 6)
            {
                generatedWord = lvl6[chosenIndexForTheWord];
            }
            else if (level == 7)
            {
                generatedWord = lvl7[chosenIndexForTheWord];
            }
            else if (level == 8)
            {
                generatedWord = lvl8[chosenIndexForTheWord];
            }
            else if (level == 9)
            {
                generatedWord = lvl9[chosenIndexForTheWord];
            }
            else if (level == 10)
            {
                generatedWord = lvl10[chosenIndexForTheWord];
            }
            else //Level Master
            {
                generatedWord = lvlMaster[chosenIndexForTheWord];
            }
            return generatedWord;
        }
        void DisplayOnUI(string generatedWord)
        {
            lblWords.Text = generatedWord;

        }
        void PlayerSubmittedTheWord()
        {
            StopCounting();
            lblCounter.Text = "";

            HandleResult(CheckAnswer());
        }
        bool CheckAnswer()
        {
            string userAnswer = txtAnswer.Text;
            if (lblWords.Text.Equals(userAnswer))
                return true;
            else
            {
                return false;
            }
        }
        void HandleResult(bool userResult)
        {
            if (userResult)
            {
                lblMotivation.Text = "Your Answer Is Correct, Press Next To Go To The Next Level";
                btnNextLevel.Enabled = true;
                btnNextLevel.Select();
            }
            else
            {
                lblMotivation.Text = "Your Answer Is Incorrect";
                if (MessageBox.Show("Your Answer Is Incorrect, Would You Like To Restart The Game?", "Game Over", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    RestartGame();
                    lblLevel1.BackColor = Color.Green;
                    StartGame();
                }
                else
                {
                    RestartGame();
                    btnStart.Enabled = true;
                    btnStart.Select();
                }
            }
        }
        void RestartLevel()
        {
            btnNextLevel.Enabled = false;
            StopCounting();
            ClearLables();
            StartGame();
        }
        void RestartGame()
        {
            ClearLables();
            DisableBeginningButtons();
            ClearLevel();
            StopCounting();
            
        }
        void ClearLables()
        {
            lblCounter.Text = "";
            lblWords.Text = "Press Start To Begin The Game";
            txtAnswer.Text = "";
            lblMotivation.Text = "In Progress";
            lblWords.BackColor = Color.Transparent;
        }
        void DisableBeginningButtons()
        {
            btnNextLevel.Enabled = false;
            btnPreviousLevel.Enabled = false;
            btnRestartGame.Enabled = false;
            btnRestartLevel.Enabled = false;
            btnSubmitAnswer.Enabled = false;
        }
        void ClearLevel()
        {
            //lblWords.BackColor = Color.Transparent;
            if (lblLevel1.BackColor == Color.Green)
            {
                lblLevel1.BackColor = Color.Transparent;
            }
            if (lblLevel2.BackColor == Color.Green)
            {
                lblLevel2.BackColor = Color.Transparent;
            }
            if (lblLevel3.BackColor == Color.Green)
            {
                lblLevel3.BackColor = Color.Transparent;
            }
            if (lblLevel4.BackColor == Color.Green)
            {
                lblLevel4.BackColor = Color.Transparent;
            }
            if (lblLevel5.BackColor == Color.Green)
            {
                lblLevel5.BackColor = Color.Transparent;
            }
            if (lblLevel6.BackColor == Color.Green)
            {
                lblLevel6.BackColor = Color.Transparent;
            }
            if (lblLevel7.BackColor == Color.Green)
            {
                lblLevel7.BackColor = Color.Transparent;
            }
            if (lblLevel8.BackColor == Color.Green)
            {
                lblLevel8.BackColor = Color.Transparent;
            }
            if (lblLevel9.BackColor == Color.Green)
            {
                lblLevel9.BackColor = Color.Transparent;
            }
            if (lblLevel10.BackColor == Color.Green)
            {
                lblLevel10.BackColor = Color.Transparent;
            }
            if (lblMasterLevel.BackColor == Color.Green) //Level Master
            {
                lblMasterLevel.BackColor = Color.Transparent;
            }
            level = 1;
        }
        void StopCounting()
        {
            theTimer.Stop();
            maxNumOfTicks = 0;
            numOfTicks = 0;
        }
        void StopTheGame()
        {
            MessageBox.Show("The Game Countdown Has Run Up!!!", "Time Is Over!", MessageBoxButtons.OK);
            //CheckAnswer();
            RestartGame();
            lblLevel1.BackColor = Color.Green;
            btnStart.Enabled = true;
            btnStart.Select();
        }

        private void lblSubmitAnswer_Click(object sender, EventArgs e)
        {
            PlayerSubmittedTheWord();
        }
        private void theTimer_Tick(object sender, EventArgs e)
        {
            numOfTicks++;
            lblCounter.Text = numOfTicks.ToString();
            if(numOfTicks >= maxNumOfTicks)
            {
                theTimer.Stop();
                StopTheGame();
            }
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            lblLevel1.BackColor = Color.Green;
            txtAnswer.Select();
            StartGame();
        }
        void CheckMistakesInRealTime()
        {
            for (int i = 0; i < txtAnswer.Text.Length; i++)
            {
                if (lblWords.Text.Length >= txtAnswer.Text.Length) {
                    if (lblWords.Text[i] == txtAnswer.Text[i])
                    {
                        lblWords.BackColor = Color.Green;
                    }
                    else
                    {
                        lblWords.BackColor = Color.Red;
                    }
                }
                else
                {
                    lblWords.BackColor = Color.Red;
                }
            }
        }
        void GetPreviousLevel()
        {
            if (lblMasterLevel.BackColor == Color.Green) //Level Master
            {
                lblMasterLevel.BackColor = Color.Transparent;
            }
            else if (lblLevel10.BackColor == Color.Green)
            {
                lblLevel10.BackColor = Color.Transparent;
            }
            else if (lblLevel9.BackColor == Color.Green)
            {
                lblLevel9.BackColor = Color.Transparent;
            }
            else if (lblLevel8.BackColor == Color.Green)
            {
                lblLevel8.BackColor = Color.Transparent;
            }
            else if (lblLevel7.BackColor == Color.Green)
            {
                lblLevel7.BackColor = Color.Transparent;
            }
            else if (lblLevel6.BackColor == Color.Green)
            {
                lblLevel6.BackColor = Color.Transparent;
            }
            else if (lblLevel5.BackColor == Color.Green)
            {
                lblLevel5.BackColor = Color.Transparent;
            }
            else if (lblLevel4.BackColor == Color.Green)
            {
                lblLevel4.BackColor = Color.Transparent;
            }
            else if (lblLevel3.BackColor == Color.Green)
            {
                lblLevel3.BackColor = Color.Transparent;
            }
            else if (lblLevel2.BackColor == Color.Green)
            {
                lblLevel2.BackColor = Color.Transparent;
            }
            else if (lblLevel1.BackColor == Color.Green)
            {
                lblLevel1.BackColor = Color.Transparent;
            }
            level--;

        }
        private void btnNextLevel_Click(object sender, EventArgs e)
        {
            btnNextLevel.Enabled = false;
            ClearLables();
            txtAnswer.Select();
            SpecifyPlayerLevel();
        }
        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = true;
            RestartGame();
        }
        private void btnRestartLevel_Click(object sender, EventArgs e)
        {
            RestartLevel();
        }

        private void txtClickEvent(object sender, EventArgs e)
        {
            btnSubmitAnswer.Select();
        }

        private void txtAnswer_TextChanged(object sender, EventArgs e)
        {
            if(!btnStart.Enabled)
            CheckMistakesInRealTime();
        }

        private void btnPreviousLevel_Click(object sender, EventArgs e)
        {
            if(level == 2)
            {
                btnPreviousLevel.Enabled = false;
            }
            if (level > 1)
            {
                StopCounting();
                btnNextLevel.Enabled = false;
                ClearLables();
                txtAnswer.Select();
                GetPreviousLevel();
                StartGame();
            }
            }

        private void tsmChangeColor_Click(object sender, EventArgs e)
        {
            if(colorDialog.ShowDialog() == DialogResult.OK)
            {
                txtAnswer.BackColor = colorDialog.Color;
            }
        }

        private void tsmChangeFont_Click(object sender, EventArgs e)
        {
            fontDialog.ShowColor = true;
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                txtAnswer.Font = fontDialog.Font;
                txtAnswer.ForeColor = fontDialog.Color;
            }
        }

        private void tsmClear_Click(object sender, EventArgs e)
        {
            txtAnswer.Clear();
        }

        private void tsmCancel_Click(object sender, EventArgs e)
        {
            cmForTextBox.Close();
        }

        private void lblMotivation_Click(object sender, EventArgs e)
        {

        }
    }
}
