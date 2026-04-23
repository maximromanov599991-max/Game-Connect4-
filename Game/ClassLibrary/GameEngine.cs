 using System;

namespace Connect4Logic
{
    /// <summary>
    /// Логика игры "4 в ряд".
    /// </summary>
    public class GameEngine
    {
        public const int Rows = 6;
        public const int Cols = 7;

        // 0 - пусто, 1 - Игрок 1, 2 - Игрок 2
        private int[,] board;
        private int currentPlayer;
        private bool isGameActive;

        /// <summary>
        /// Инициализация новой игры
        /// </summary>
        public GameEngine()
        {
            Reset();
        }

        /// <summary>
        /// Сброс игры в начальное состояние
        /// </summary>
        public void Reset()
        {
            board = new int[Rows, Cols];
            currentPlayer = 1;
            isGameActive = true;
        }

        /// <summary>
        /// Попытка сделать ход в колонку.
        /// </summary>
        /// <param name="col">Номер колонки (0-6)</param>
        /// <returns>True, если ход успешен, False, если колонка полна</returns>
        public bool MakeMove(int col)
        {
            if (!isGameActive) return false;

            // Ищем самую нижнюю пустую ячейку в колонке
            for (int r = Rows - 1; r >= 0; r--)
            {
                if (board[r, col] == 0)
                {
                    board[r, col] = currentPlayer;

                    // Проверка победы
                    if (CheckWin(r, col, currentPlayer))
                    {
                        isGameActive = false;
                        return true;
                    }

                    // Передача хода
                    currentPlayer = (currentPlayer == 1) ? 2 : 1;
                    return true;
                }
            }
            return false; // Колонка полна
        }

        /// <summary>
        /// Проверка победы для игрока, который только что ходил
        /// </summary>
        private bool CheckWin(int row, int col, int player)
        {
            // Направления: горизонталь, вертикаль, диагональ \, диагональ /
            int[][] directions = {
                new int[]{0, 1}, new int[]{1, 0}, new int[]{1, 1}, new int[]{1, -1}
            };

            foreach (var dir in directions)
            {
                int count = 1; // Текущая фишка

                // Смотрим в одну сторону
                count += CountInDirection(row, col, dir[0], dir[1], player);
                // Смотрим в обратную сторону
                count += CountInDirection(row, col, -dir[0], -dir[1], player);

                if (count >= 4) return true;
            }
            return false;
        }

        /// <summary>
        /// Подсчет фишек в конкретном направлении
        /// </summary>
        private int CountInDirection(int row, int col, int dRow, int dCol, int player)
        {
            int count = 0;
            int r = row + dRow;
            int c = col + dCol;

            while (r >= 0 && r < Rows && c >= 0 && c < Cols && board[r, c] == player)
            {
                count++;
                r += dRow;
                c += dCol;
            }
            return count;
        }

        // Геттеры для доступа UI к данным
        public int GetBoardValue(int r, int c) => board[r, c];
        public int CurrentPlayer => currentPlayer;
        public bool IsGameActive => isGameActive;
    }
}
