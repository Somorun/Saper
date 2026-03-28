using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        int rows = 10;
        int cols = 10;
        int minesCount = 15;

        Button[,] buttons;
        bool[,] mines;
        int[,] numbers;
        bool[,] flags;

        int openedCells = 0;
        int flagsPlaced = 0;
        int seconds = 0;

        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
            InitGame();
        }

        //  НОВАЯ ИГРА
        private void btnNew_Click(object sender, EventArgs e)
        {
            InitGame();
        }

        //  СЛОЖНОСТЬ
        private void cmbDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDifficulty.SelectedIndex == 0) SetDifficulty(8, 8, 10);
            if (cmbDifficulty.SelectedIndex == 1) SetDifficulty(10, 10, 15);
            if (cmbDifficulty.SelectedIndex == 2) SetDifficulty(16, 16, 40);
        }

        //  ТАЙМЕР
        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;
            lblTime.Text = $"Время: {seconds}";
        }

        //  ИНИЦИАЛИЗАЦИЯ ИГРЫ
        void InitGame()
        {
            field.Controls.Clear();

            buttons = new Button[rows, cols];
            mines = new bool[rows, cols];
            numbers = new int[rows, cols];
            flags = new bool[rows, cols];

            openedCells = 0;
            flagsPlaced = 0;
            seconds = 0;

            lblTime.Text = "Время: 0";
            lblMines.Text = $"Мины: {minesCount}";

            timer1.Stop();
            timer1.Start();

            // настройка сетки
            field.RowCount = rows;
            field.ColumnCount = cols;

            field.RowStyles.Clear();
            field.ColumnStyles.Clear();

            for (int i = 0; i < rows; i++)
                field.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

            for (int j = 0; j < cols; j++)
                field.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));

            // создание кнопок
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;
                    btn.Margin = new Padding(1);
                    btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    btn.BackColor = Color.LightGray;

                    btn.Tag = new Point(i, j);
                    btn.MouseUp += CellMouseUp;

                    field.Controls.Add(btn, j, i);
                    buttons[i, j] = btn;
                }
            }

            PlaceMines();
            CalculateNumbers();
        }

        //  РАССТАНОВКА МИН
        void PlaceMines()
        {
            int placed = 0;

            while (placed < minesCount)
            {
                int r = rand.Next(rows);
                int c = rand.Next(cols);

                if (!mines[r, c])
                {
                    mines[r, c] = true;
                    placed++;
                }
            }
        }

        //  ПОДСЧЁТ ЧИСЕЛ
        void CalculateNumbers()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (mines[i, j]) continue;

                    int count = 0;

                    for (int x = -1; x <= 1; x++)
                    {
                        for (int y = -1; y <= 1; y++)
                        {
                            int ni = i + x;
                            int nj = j + y;

                            if (ni >= 0 && nj >= 0 && ni < rows && nj < cols)
                            {
                                if (mines[ni, nj]) count++;
                            }
                        }
                    }

                    numbers[i, j] = count;
                }
            }
        }

        //  КЛИК ПО КЛЕТКЕ
        void CellMouseUp(object sender, MouseEventArgs e)
        {
            Button btn = sender as Button;
            Point p = (Point)btn.Tag;

            int i = p.X;
            int j = p.Y;

            // ПКМ → флаг
            if (e.Button == MouseButtons.Right)
            {
                ToggleFlag(i, j);
                return;
            }

            if (flags[i, j]) return;

            // если мина
            if (mines[i, j])
            {
                btn.Text = "💣";
                btn.BackColor = Color.Red;
                GameOver(false);
            }
            else
            {
                OpenCell(i, j);
                CheckWin();
            }
        }

        //  ФЛАГ
        void ToggleFlag(int i, int j)
        {
            if (!buttons[i, j].Enabled) return;

            flags[i, j] = !flags[i, j];
            buttons[i, j].Text = flags[i, j] ? "🚩" : "";

            flagsPlaced += flags[i, j] ? 1 : -1;
            lblMines.Text = $"Мины: {minesCount - flagsPlaced}";
        }

        //  ОТКРЫТИЕ КЛЕТКИ
        void OpenCell(int i, int j)
        {
            if (i < 0 || j < 0 || i >= rows || j >= cols) return;

            Button btn = buttons[i, j];

            if (!btn.Enabled || flags[i, j]) return;

            btn.Enabled = false;
            btn.BackColor = Color.White;
            openedCells++;

            int num = numbers[i, j];

            if (num > 0)
            {
                btn.Text = num.ToString();
                btn.ForeColor = GetNumberColor(num);
            }
            else
            {
                for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                        OpenCell(i + x, j + y);
            }
        }

        //  ЦВЕТА ЧИСЕЛ
        Color GetNumberColor(int num)
        {
            switch (num)
            {
                case 1: return Color.Blue;
                case 2: return Color.Green;
                case 3: return Color.Red;
                case 4: return Color.DarkBlue;
                case 5: return Color.DarkRed;
                case 6: return Color.Teal;
                case 7: return Color.Black;
                case 8: return Color.Gray;
                default: return Color.Black;
            }
        }

        //  КОНЕЦ ИГРЫ
        void GameOver(bool win)
        {
            timer1.Stop();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (mines[i, j])
                    {
                        buttons[i, j].Text = "💣";
                        buttons[i, j].BackColor = Color.LightCoral;
                    }

                    buttons[i, j].Enabled = false;
                }
            }

            MessageBox.Show(win ? "Победа!" : "Вы проиграли!");
        }

        //  ПРОВЕРКА ПОБЕДЫ
        void CheckWin()
        {
            if (openedCells == rows * cols - minesCount)
            {
                GameOver(true);
            }
        }

        //  СЛОЖНОСТЬ
        void SetDifficulty(int r, int c, int m)
        {
            rows = r;
            cols = c;
            minesCount = m;
            InitGame();
        }
    }
}