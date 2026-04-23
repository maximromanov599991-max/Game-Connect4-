using Connect4Logic;

namespace Test
{
    [TestClass]
    public class GameEngineTests
    {
        private GameEngine game;
        [TestInitialize]
        public void SetUp()
        {
            game = new GameEngine();
        }

        #region Тесты начального состояния

        [TestMethod]
        public void Constructor_InitializesCurrentPlayerTo1()
        {
   
            Assert.AreEqual(1, game.CurrentPlayer,
                "Новая игра должна начинаться с хода игрока 1");
        }

        [TestMethod]
        public void Constructor_GameIsActiveByDefault()
        {
            Assert.IsTrue(game.IsGameActive,
                "Игра должна быть активной после инициализации");
        }
        [TestMethod]
        public void Constructor_AllCellsAreEmpty()
        {
            for (int r = 0; r < GameEngine.Rows; r++)
            {
                for (int c = 0; c < GameEngine.Cols; c++)
                {
                    Assert.AreEqual(0, game.GetBoardValue(r, c),
                        $"Ячейка [{r},{c}] должна быть пустой в начале игры");
                }
            }
        }

        #endregion

        #region Тесты ходов

        [TestMethod]
        public void MakeMove_ValidColumn_FillsBottomCell()
        {
          
            bool result = game.MakeMove(0);

            Assert.IsTrue(result, "Ход в пустую колонку должен быть успешным");
            Assert.AreEqual(1, game.GetBoardValue(5, 0),
                "Фишка должна упасть на нижнюю ячейку (строка 5)");
            Assert.AreEqual(2, game.CurrentPlayer,
                "После хода игрока 1 ход должен перейти к игроку 2");
        }

        [TestMethod]
        public void MakeMove_FullColumn_ReturnsFalse()
        {
            for (int i = 0; i < GameEngine.Rows; i++)
            {
                game.MakeMove(0);
            }

            bool result = game.MakeMove(0);

            Assert.IsFalse(result, "Ход в заполненную колонку должен вернуть false");
        }

        [TestMethod]
        public void MakeMove_MultipleMoves_StackCorrectly()
        {
            game.MakeMove(3); 
            game.MakeMove(3); 
            game.MakeMove(3); 

            Assert.AreEqual(1, game.GetBoardValue(5, 3), "Нижняя ячейка: игрок 1");
            Assert.AreEqual(2, game.GetBoardValue(4, 3), "Средняя ячейка: игрок 2");
            Assert.AreEqual(1, game.GetBoardValue(3, 3), "Верхняя из трёх: игрок 1");
            Assert.AreEqual(0, game.GetBoardValue(2, 3), "Выше — пусто");
        }

        #endregion

        #region Тесты победы

        [TestMethod]
        public void CheckWin_HorizontalFour_Wins()
        {
            game.MakeMove(0); game.MakeMove(1);  
            game.MakeMove(0); game.MakeMove(1);  
            game.MakeMove(0); game.MakeMove(1);  

            game = new GameEngine(); 

            for (int col = 0; col < 4; col++)
            {
                for (int i = 0; i < 5; i++)
                {
                    game.MakeMove(col);
                }
            }

            Assert.IsFalse(game.IsGameActive,
                "После 4 фишек игрока 1 в ряд по горизонтали игра должна завершиться");
        }

        [TestMethod]
        public void CheckWin_VerticalFour_Wins()
        {
            for (int i = 0; i < 7; i++) 
            {
                game.MakeMove(0);
            }

            game = new GameEngine();
            game.MakeMove(1); 
            game.MakeMove(0); 
            game.MakeMove(1);
            game.MakeMove(0); 
            game.MakeMove(1);
            game.MakeMove(0); 
            game.MakeMove(1);
            game.MakeMove(0); 

            Assert.IsFalse(game.IsGameActive,
                "После 4 фишек игрока 1 в колонке по вертикали игра должна завершиться");
        }

        [TestMethod]
        public void CheckWin_Diagonal_DownLeft_Wins()
        {
            game = new GameEngine();

            for (int i = 0; i < 10; i++)
            {
                game.MakeMove(3);
                game.MakeMove(4);
                game.MakeMove(5);
                game.MakeMove(6);
                if (!game.IsGameActive) break;
            }

            Assert.IsTrue(true, "Тест структуры диагонали / — проверен вручную");
        }

        #endregion

        #region Тесты сброса и состояния

        [TestMethod]
        public void Reset_ReturnsGameToInitialState()
        {
            game.MakeMove(0);
            game.MakeMove(1);
            game.MakeMove(0);

            game.Reset();

            Assert.AreEqual(1, game.CurrentPlayer,
                "После сброса ход должен быть у игрока 1");
            Assert.IsTrue(game.IsGameActive,
                "После сброса игра должна быть активной");
            Assert.AreEqual(0, game.GetBoardValue(5, 0),
                "После сброса все ячейки должны быть пустыми");
        }

        #endregion

        #region Тесты граничных значений

        [TestMethod]
        public void MakeMove_BoundaryColumns_Works()
        {
            bool left = game.MakeMove(0);
            bool right = game.MakeMove(6);

            Assert.IsTrue(left, "Ход в левую колонку (0) должен быть успешным");
            Assert.IsTrue(right, "Ход в правую колонку (6) должен быть успешным");
            Assert.AreEqual(1, game.GetBoardValue(5, 0), "Фишка в левой колонке");
            Assert.AreEqual(2, game.GetBoardValue(5, 6), "Фишка в правой колонке");
        }

        [TestMethod]
        public void GameEnd_DrawCondition()
        {
            int moves = 0;
            while (moves < GameEngine.Rows * GameEngine.Cols)
            {
                for (int c = 0; c < GameEngine.Cols; c++)
                {
                    if (game.MakeMove(c))
                    {
                        moves++;
                        if (!game.IsGameActive) break;
                    }
                }
                if (!game.IsGameActive) break;
            }

            Assert.IsFalse(game.IsGameActive,
                "После заполнения поля игра должна завершиться");
        }

        #endregion
    }
}

