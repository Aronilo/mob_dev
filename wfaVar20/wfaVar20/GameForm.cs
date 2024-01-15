using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace wfaVar20
{
    public partial class GameForm : Form
    {
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        private int _difficulty = 0;
        private Random random = new Random();
        Button[,] buttons = new Button[0,0];
        List<int> buttonRows = new List<int>();
        Label rightLabel = new Label();
        Label wrongLabel = new Label();
        int rows = 5;
        int columns = 5;
        private int rowSumm = 0;
        private int buttonRowsSumm = 0;
        private int minSumm = 0;
        private int rightCount = 0;
        private int wrongCount = 0;
        private int countdown = 10;
        public GameForm(int difficulty)
        {
            

            timer.Interval = 1000;

            timer.Tick += Timer_Tick;

            timer.Start();


            _difficulty = difficulty;
            this.Text = "TrainingProgrammVar20";
            InitializeComponent();
            StartGame();
        }

        private void StartGame()
        {
            if(_difficulty == 0)
            {
                rows = 5;
                columns = 5;
            }
            if (_difficulty == 1)
            {
                rows = 7;
                columns = 7;
            }
            if (_difficulty == 2)
            {
                rows = 10;
                columns = 10;
            }
            buttons = new Button[rows, columns];
            int startX = 10;
            int startY = 100;
            int buttonWidth = 50;
            int buttonHeight = 20;
            int spacingX = 5;
            int spacingY = 5;

            
            rightLabel.Location = new Point(startX, 10);
            rightLabel.Text = "Верно: ";
            
            wrongLabel.Location = new Point(startX, 50);
            wrongLabel.Text = "Неверно: ";

            this.Controls.Add(rightLabel);
            this.Controls.Add(wrongLabel);

            for (int i = 0; i < rows; i++)
            {
                buttonRowsSumm = 0;
                for (int j = 0; j < columns; j++)
                {
                    Random randomColor = new Random();
                    Button button = new Button();
                    if (random.Next(0, 3) == 0)
                    {
                        button.ForeColor = Color.Red;
                    }else
                    {
                        button.ForeColor = Color.Blue;
                    }
                    button.Text = random.Next(0, 30).ToString();
                    button.Location = new Point(startX + (buttonWidth + spacingX) * j, startY + (buttonHeight + spacingY) * i);
                    button.Size = new Size(buttonWidth, buttonHeight);
                    buttons[i, j] = button;
                    button.BackColor = Color.White;
                    this.Controls.Add(button);
                    button.MouseHover += OnButtonHoverEnter;
                    button.MouseLeave += OnButtonHoverExit;
                    button.Click += OnButtonClick;
                }
                for (int j = 0; j < columns; j++)
                {
                    if(buttons[i, j].ForeColor != Color.Red)
                    buttonRowsSumm += int.Parse(buttons[i, j].Text);
                }
                buttonRows.Add(buttonRowsSumm);
            }
            minSumm = buttonRows.Min();

        }

        private void ChangeText()
        {
            buttonRows.Clear();
            for (int i = 0; i < rows; i++)
            {
                buttonRowsSumm = 0;
                for (int j = 0; j < columns; j++)
                {
                    if (random.Next(0, 3) == 0)
                    {
                        buttons[i, j].ForeColor = Color.Red;
                    }
                    else
                    {
                        buttons[i, j].ForeColor = Color.Blue;
                    }
                    buttons[i, j].Text = random.Next(0, 30).ToString();
                }
                for (int j = 0; j < columns; j++)
                {
                    if (buttons[i, j].ForeColor != Color.Red)
                        buttonRowsSumm += int.Parse(buttons[i, j].Text);
                }
                buttonRows.Add(buttonRowsSumm);
            }
            minSumm = buttonRows.Min();
        }


        private void OnButtonHoverEnter(object? sender, EventArgs e)
        {
            if (sender is Button && sender != null)
            {
                Button hoveredButton = sender as Button;
                foreach (Button button in buttons)
                {
                    if (button.Location.Y == hoveredButton.Location.Y)
                    {
                        button.BackColor = Color.Yellow;
                    }
                }
            }
        }

        

        private void OnButtonHoverExit(object? sender, EventArgs e)
        {
            if (sender != null)
            {
                if (sender is Button)
                {
                    Button hoveredButton = sender as Button;
                    foreach (Button button in buttons)
                    {
                        if (button.Location.Y == hoveredButton.Location.Y)
                        {
                            button.BackColor = Color.White;
                        }
                    }
                }
            }
        }

        private void OnButtonClick(object? sender, EventArgs e)
        {
            rowSumm =0;
            if (sender != null)
            {
                if (sender is Button)
                {
                    Button hoveredButton = sender as Button;
                    foreach (Button button in buttons)
                    {
                        if (button.Location.Y == hoveredButton.Location.Y)
                        {
                            if (button.ForeColor == Color.Blue)
                            {
                                rowSumm += int.Parse(button.Text);
                            }
                        }
                    }
                }
            }
            if (rowSumm == minSumm)
            {
                rightCount++;
                rightLabel.Text = $"Верно: {rightCount}";
                countdown = 10;
                this.Text = countdown.ToString();
            } else
            { 
                wrongCount++;
                wrongLabel.Text = $"Неверно: {wrongCount}";
                countdown = 10;
                this.Text = countdown.ToString();
            }
            ChangeText();

        }


        private void Timer_Tick(object sender, EventArgs e)
        {
            countdown--;
            this.Text = countdown.ToString();
            if (countdown == 0)
            {
                wrongCount++;
                wrongLabel.Text = $"Неверно: {wrongCount}";
                countdown = 10;
                ChangeText();
            }
        }

    }
}
