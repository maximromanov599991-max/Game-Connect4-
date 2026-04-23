using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Connect4Logic;//Подключение библиотеки классов

namespace GameForm
{
    public partial class Menu : Form
    {
        public Menu()
        {
            try
            {
                InitializeComponent(); // Стандартный метод дизайнера
                GameEngine testEngine = new GameEngine();
                lblTitle.Text = $"ЧЕТЫРЕ В РЯД v{testEngine.GetType().Assembly.GetName().Version?.Major ?? 1}.0";
            }
            catch (Exception ex)
            {
                // Обработка потенциальных исключений
                MessageBox.Show($"Критическая ошибка запуска: {ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        /// <summary>
        /// Нажатие кнопки "ИГРАТЬ". Скрывает меню и открывает форму самой игры.
        /// </summary>
        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                // только обрабатывает ввод и вызывает другие компоненты
                this.Hide(); // Скрываем главное меню

                // Создаем и показываем форму игры
                using (Game gameForm = new Game())
                {
                    gameForm.ShowDialog(); // Ждем, пока игрок закончит партию
                }

                this.Show(); // Возвращаемся в меню после закрытия игры
            }
            catch (Exception ex)
            {
                // Вывод ошибки
                MessageBox.Show($"Не удалось запустить игру:\n{ex.Message}",
                                "Ошибка запуска", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Show(); // Гарантируем возврат в меню
            }
        }

        /// <summary>
        /// Нажатие кнопки "ОБ ИГРЕ".Выводит информационное сообщение с правилами.
        /// </summary>
        private void btnAbout_Click(object sender, EventArgs e)
        {
            try
            {
                string rules = "ПРАВИЛА ИГРЫ:\n\n" +
                               "1. Игроки ходят по очереди.\n" +
                               "2. Нажмите на колонку, чтобы бросить фишку.\n" +
                               "3. Фишка падает вниз до первой пустой ячейки.\n" +
                               "4. Побеждает тот, кто первым соберёт 4 фишки\n" +
                               "   в ряд (горизонтально, вертикально или по диагонали).\n\n" +
                               "Удачи!";

                MessageBox.Show(rules, "О игре Connect 4",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отображения справки: {ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}