using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Connect4Logic; //Подключение библиотеки классов

namespace GameForm

{
    public partial class Game : Form
    {
        private GameEngine game; // Экземпляр логики игры
        private Button[,] cellButtons; // Массив кнопок-ячеек
        private Color player1Color = Color.Red;
        private Color player2Color = Color.Yellow;

        public Game()
        {
            try
            {
                InitializeComponent();
                InitializeGame();
            }
            catch (Exception ex)
            {
                // Обработка исключений
                MessageBox.Show($"Ошибка инициализации игры: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        /// <summary>
        /// Инициализация игры:привязка кнопок к массиву, очистка поля.
        /// </summary>
        private void InitializeGame()
        {
            game = new GameEngine();
            cellButtons = new Button[GameEngine.Rows, GameEngine.Cols];

            // Привязываем кнопки ячеек к массиву по именам
            for (int r = 0; r < GameEngine.Rows; r++)
            {
                for (int c = 0; c < GameEngine.Cols; c++)
                {
                    string btnName = $"btnCell_{r}_{c}";
                    Control[] found = this.Controls.Find(btnName, true);
                    if (found.Length > 0 && found[0] is Button)
                    {
                        cellButtons[r, c] = (Button)found[0];
                    }
                }
            }

            ClearBoard();
            UpdateStatusLabel();
        }

        /// <summary>
        /// Очищает игровое поле (все ячейки белые).
        /// </summary>
        private void ClearBoard()
        {
            for (int r = 0; r < GameEngine.Rows; r++)
            {
                for (int c = 0; c < GameEngine.Cols; c++)
                {
                    if (cellButtons[r, c] != null)
                    {
                        cellButtons[r, c].BackColor = Color.White;
                        cellButtons[r, c].FlatStyle = FlatStyle.Standard;
                    }
                }
            }
        }

        /// <summary>
        /// Обновляет метку статуса в зависимости от состояния игры.
        /// </summary>
        private void UpdateStatusLabel()
        {
            if (!game.IsGameActive)
            {
                int winner = GetWinnerFromBoard();
                if (winner == 0)
                {
                    lblStatus.Text = "Игра окончена: НИЧЬЯ!";
                    lblStatus.ForeColor = Color.DarkBlue;
                }
                else
                {
                    lblStatus.Text = $"ПОБЕДИЛ ИГРОК {winner}!";
                    lblStatus.ForeColor = winner == 1 ? Color.Red : Color.Orange;
                }
            }
            else
            {
                lblStatus.Text = $"Ход игрока {game.CurrentPlayer}. Выберите колонку.";
                lblStatus.ForeColor = Color.Black;
            }

            // Обновляем метку текущего игрока
            lblCurrentPlayer.Text = $"Ход: Игрок {game.CurrentPlayer} ({(game.CurrentPlayer == 1 ? "Красный" : "Желтый")})";
            lblCurrentPlayer.ForeColor = game.CurrentPlayer == 1 ? player1Color : player2Color;
        }

        /// <summary>
        /// Определяет победителя по текущему состоянию поля.
        /// </summary>
        /// <returns>0 - ничья, 1 - игрок 1, 2 - игрок 2</returns>
        private int GetWinnerFromBoard()
        {
            // Простая проверка: если есть 4 в ряд — возвращаем игрока
            for (int r = 0; r < GameEngine.Rows; r++)
            {
                for (int c = 0; c < GameEngine.Cols; c++)
                {
                    int player = game.GetBoardValue(r, c);
                    if (player != 0 && CheckWinAt(r, c, player))
                        return player;
                }
            }
            return 0; // Ничья
        }

        /// <summary>
        /// Проверяет, есть ли победа в позиции (r, c) для игрока.
        /// </summary>
        private bool CheckWinAt(int row, int col, int player)
        {
            int[][] directions = {
                new int[]{0, 1}, new int[]{1, 0}, new int[]{1, 1}, new int[]{1, -1}
            };

            foreach (var dir in directions)
            {
                int count = 1;
                count += CountInDirection(row, col, dir[0], dir[1], player);
                count += CountInDirection(row, col, -dir[0], -dir[1], player);
                if (count >= 4) return true;
            }
            return false;
        }

        private int CountInDirection(int row, int col, int dRow, int dCol, int player)
        {
            int count = 0;
            int r = row + dRow;
            int c = col + dCol;
            while (r >= 0 && r < GameEngine.Rows && c >= 0 && c < GameEngine.Cols &&
                   game.GetBoardValue(r, c) == player)
            {
                count++;
                r += dRow;
                c += dCol;
            }
            return count;
        }

        /// <summary>
        /// Обработчик клика по кнопке колонки. Делает ход в выбранную колонку.
        /// </summary>
        private void ColumnButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!game.IsGameActive)
                {
                    MessageBox.Show("Игра окончена! Начните новую игру.",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Button btn = sender as Button;
                if (btn == null) return;

                // Определяем номер колонки из имени кнопки (btnCol0 -> 0)
                int col = int.Parse(btn.Name.Substring(6));

                if (col < 0 || col >= GameEngine.Cols)
                    return;

                // Проверяем, не заполнена ли колонка
                if (game.GetBoardValue(0, col) != 0)
                {
                    MessageBox.Show("Эта колонка заполнена! Выберите другую.",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Делаем ход через библиотеку
                bool success = game.MakeMove(col);

                if (success)
                {
                    // Обновляем визуальное отображение
                    UpdateBoardVisuals();
                    UpdateStatusLabel();

                    // Если игра окончена — показываем результат
                    if (!game.IsGameActive)
                    {
                        ShowResult();
                    }
                }
            }
            catch (Exception ex)
            {
                // Обработка исключений
                MessageBox.Show($"Ошибка хода: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обновляет цвета всех ячеек согласно состоянию поля.
        /// </summary>
        private void UpdateBoardVisuals()
        {
            for (int r = 0; r < GameEngine.Rows; r++)
            {
                for (int c = 0; c < GameEngine.Cols; c++)
                {
                    int val = game.GetBoardValue(r, c);
                    if (val == 1)
                        cellButtons[r, c].BackColor = player1Color;
                    else if (val == 2)
                        cellButtons[r, c].BackColor = player2Color;
                    else
                        cellButtons[r, c].BackColor = Color.White;
                }
            }
        }

        /// <summary>
        /// Кнопка "Новая игра" — сбрасывает состояние и очищает поле.
        /// </summary>
        private void btnNewGame_Click(object sender, EventArgs e)
        {
            try
            {
                game.Reset();
                ClearBoard();
                UpdateStatusLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сброса: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Кнопка "В меню" — закрывает форму игры и возвращает в главное меню.
        /// </summary>
        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Показывает результат после окончания игры.
        /// </summary>
        private void ShowResult()
        {
            int winner = GetWinnerFromBoard();
            try
            {
                if (winner == 1)
                {
                    MessageBox.Show("ПОБЕДИЛ КРАСНЫЙ!");
                }
                else if (winner == 2)
                {
                    MessageBox.Show("ПОБЕДИЛ ЖЁЛТЫЙ!");
                }
                else
                {
                    MessageBox.Show("НИЧЬЯ!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка вывода победителя: {ex.Message}");
            }
        }
    }
}
