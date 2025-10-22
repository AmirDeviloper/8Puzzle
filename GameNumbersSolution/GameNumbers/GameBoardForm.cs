using GameNumbers.GameParts;
using GameNumbers.OOP;
using GameNumbers.Solver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameNumbers
{
    public partial class GameBoardForm : Form
    {
        public static string[, ] _arr, _finalArray;
        private TimeSpan _startTime; 
        private int _size;
        private string EMPTY_PATH = " ";
        public static string NewState = "";
        public static int count = 0;
        public GameBoardForm()
        {
            _size = 3;
            _arr = new string[_size, _size];
            _finalArray = new string[_size, _size];
            InitializeComponent();
        }

        private List<string> GetNeighbours(int i, int j)
        {

            var neighbors = new List<string>();
            if (i == 0 && j == 0)
                neighbors.AddRange(new string[] { "01", "10" });
            else if (i == 0 && j == 1)
                neighbors.AddRange(new string[] { "00", "11", "02" });
            else if (i == 0 && j == 2)
                neighbors.AddRange(new string[] { "01", "12" });

            else if (i == 1 && j == 0)
                neighbors.AddRange(new string[] { "00", "11", "20" });
            else if (i == 1 && j == 1)
                neighbors.AddRange(new string[] { "01", "02", "10", "12" });
            else if (i == 1 && j == 2)
                neighbors.AddRange(new string[] { "02", "11", "22" });

            else if (i == 2 && j == 0)
                neighbors.AddRange(new string[] { "10", "21" });
            else if (i == 2 && j == 1)
                neighbors.AddRange(new string[] { "20", "11", "22" });
            else if (i == 2 && j == 2)
                neighbors.AddRange(new string[] { "12", "21" });

            var result = new List<string>();

            foreach (var item in neighbors)
            {
                Point p = ArrayPosition(item);
                result.Add(_arr[p.X, p.Y]);
            }

            return result;
        }

        private void PrintMatrix()
        {
            finalResultLabel.Text = "";
            for (int i = 0; i < _size; i++)
            {
                for (int j = 0; j < _size; j++)
                    finalResultLabel.Text += (_finalArray[i, j] + "   ");

                finalResultLabel.Text += "\n";
            }
        }
        private IEnumerable<Button> GetPlayButtons()
        {
            return Controls.OfType<Button>()
                .Where(b => b.Name.Contains("button_"));
        }

        private Button GetEmptyPlayButton()
        {
            return GetPlayButtons().Where(b => b.Text == EMPTY_PATH).FirstOrDefault();
        }

        private void ClearButtons()
        {
            var buttons = GetPlayButtons();
            foreach (var button in GetPlayButtons())
                button.Text = " ";
        }
        private void InitilizeButtonsRandom(string[, ] arr)
        {
            ClearButtons();
            var buttons = GetPlayButtons()
                .ToList()
                .Shuffle();

            int i = 0;
            for (int num = 1; num <= (_size * _size) - 1; num++)
                buttons[i++].Text = num.ToString();

            UpdateMatrix(arr);
        }

        private void UpdateMatrix(string [, ] arr)
        {
            foreach (var button in GetPlayButtons())
            {
                var pos = ArrayPosition(button);
                arr[pos.X, pos.Y] = button.Text;
            }
        }
        
        private bool IsWin()
        {
            for (int i = 0; i < _size; i++)
                for (int j = 0; j < _size; j++)
                    if (_arr[i, j] != _finalArray[i, j])
                        return false;

            return true;
        }
        private void GameBoardForm_Load(object sender, EventArgs e)
        {
            ButtonEnabled(false);
        }

        private void StartGame()
        {
            InitilizeButtonsRandom(_finalArray);
            PrintMatrix();
            ChangeButtonColor(GetPlayButtons().ToList(), Color.Lime);
            startButton.Enabled = gameTime.Enabled = false;

            Thread.Sleep(3000);
            
            InitilizeButtonsRandom(_arr);
            _startTime = new TimeSpan(0, (int)gameTime.Value, 0);
            ButtonEnabled(true);

            foreach (var radio in Controls.OfType<RadioButton>())
                radio.Enabled = false;

            gameTimer.Start();
            ChangeButtonColor(GetPlayButtons().ToList(), Color.Gray);

        }
        
        private int[, ] String2IntMatrix(string[, ] arr)
        {
            int[,] result = new int[_size, _size];
            for (int i = 0; i < _size; i++)
                for (int j = 0; j < _size; j++)
                    result[i, j] = arr[i, j] == " " ? 0 : int.Parse(arr[i, j]);

            return result;

        }
        private void StartAI(Solver.Solver func)
        {
            var board = new Board(String2IntMatrix(_finalArray));
            var startingState = new State(board, null, null, 0);

            foreach (var button in GetPlayButtons())
                button.Enabled = false;

            updateLabelTimer.Start();
            func.Solve(startingState);
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            StartGame();

            if (bfsRadio.Checked)
                StartAI(new BfsSolver(String2IntMatrix(_arr)));

            else if(dfsRadio.Checked)
                StartAI(new DfsSolver(String2IntMatrix(_arr)));

            else if (astarRadio.Checked)
                StartAI(new AStarSolver(String2IntMatrix(_arr)));

        }

        private Point ArrayPosition(Button button)
        {
            return ArrayPosition(button.AccessibleName);
        }

        private Point ArrayPosition(string buttonName)
        {
            int row = int.Parse(buttonName[0].ToString());
            int col = int.Parse(buttonName[1].ToString());

            return new Point(row, col);
        }
        
        private void ChangeButtonColor(List<Button> buttons, Color color)
        {
            foreach (var button in buttons)
                button.BackColor = color;
        }

        private void SwapButtonsText(Button b1, Button b2)
        {
            string temp = b1.Text;
            b1.Text = b2.Text;
            b2.Text = temp;
        }

        private async void GameResult(string title, Color color)
        {
            timeRemainder.Text = title;
            timeRemainder.ForeColor = color;

            for (int i = 0; i < 5; i++)
            {
                ChangeButtonColor(GetPlayButtons().ToList(), Color.WhiteSmoke);
                await Task.Delay(500);
                ChangeButtonColor(GetPlayButtons().ToList(), color);
                await Task.Delay(500);
            }
        }
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            _startTime = new TimeSpan(_startTime.Hours, _startTime.Minutes, _startTime.Seconds - 1);
            timeRemainder.Text = $"Remain: {_startTime.Minutes}:{_startTime.Seconds}";

            if (_startTime.Minutes == 0 && _startTime.Seconds == 0)
            {
                GameResult("You Lose.", Color.DarkRed);
                gameTimer.Stop();
                updateLabelTimer.Stop();
                ButtonEnabled(false);
            }
        }

        private void ButtonEnabled(bool state)
        {
            foreach (var button in GetPlayButtons())
                button.Enabled = state;
        }

        private void updateLabelTimer_Tick(object sender, EventArgs e)
        {
            finalResultLabel.Text = NewState;
            countLabel.Text = $"#: {count}";

            if (IsWin())
            {
                updateLabelTimer.Enabled = false;
                gameTimer.Stop();
                ButtonEnabled(false);
                GameResult("Bot Win.", Color.Cyan);
            }

        }

        private void dfsRadio_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void bfsRadio_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("@AmirDevil", "About Creator", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void game_buttons_Click(object sender, EventArgs e)
        {
            var selected_button = (Button)sender;

            if (selected_button.Text != EMPTY_PATH)
            {
                var pos = ArrayPosition(selected_button);
                var neighbers = GetNeighbours(pos.X, pos.Y);

                if (neighbers.Contains(EMPTY_PATH))
                {
                    ChangeButtonColor(new List<Button>() { selected_button, GetEmptyPlayButton() }, Color.Lime);
                    await Task.Delay(1000);

                    countLabel.Text = $"#: {++count}";
                    SwapButtonsText(selected_button, GetEmptyPlayButton());
                    UpdateMatrix(_arr);
                    ChangeButtonColor(GetPlayButtons().ToList(), Color.Gray);
                    if(IsWin())
                    {
                        gameTimer.Stop();
                        ButtonEnabled(false);
                        GameResult("You Win.", Color.Cyan);
                    }
                }
                else
                {
                    ChangeButtonColor(new List<Button>() { selected_button, GetEmptyPlayButton() }, Color.DarkRed);
                    await Task.Delay(1000);
                    ChangeButtonColor(GetPlayButtons().ToList(), Color.Gray);
                }

            }

        }
    }
}
