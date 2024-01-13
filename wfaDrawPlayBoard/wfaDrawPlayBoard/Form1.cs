using System;
using System.Drawing;
using System.Windows.Forms;
namespace wfaDrawPlayBoard

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Start();
            
        }

        private void Start()
        {
            // Создаем экземпляр шахматной доски
            Chessboard chessboard = new Chessboard(100, Color.White, Color.Black);

            // Рисуем шахматную доску
            Bitmap chessboardImage = chessboard.DrawBoard();
           
            PictureBox pictureBox = new PictureBox
            {
                Image = chessboardImage,
                Location = new Point(50, 50),
                Size = new Size(chessboardImage.Width, chessboardImage.Height)
            };

            this.Controls.Add(pictureBox);
        }
    }
        public abstract class GameBoard
        {
            protected int cellSize; // Размер ячейки
            protected int numCells; // Количество ячеек
            protected Color cellColor; // Цвет ячейки
            protected Color backgroundColor; // Цвет фона

            public GameBoard(int cellSize, int numCells, Color cellColor, Color backgroundColor)
            {
                this.cellSize = cellSize;
                this.numCells = numCells;
                this.cellColor = cellColor;
                this.backgroundColor = backgroundColor;
            }

            // Абстрактный метод для рисования доски
            public abstract Bitmap DrawBoard();
        }
        public class Chessboard : GameBoard
        {
            public Chessboard(int cellSize, Color cellColor, Color backgroundColor)
                : base(cellSize, 9, cellColor, backgroundColor)
            {
            }

            public override Bitmap DrawBoard()
            {
                int boardSize = cellSize * numCells;
                Bitmap bitmap = new Bitmap(boardSize, boardSize);

                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(backgroundColor);

                    for (int row = 1; row < numCells; row++)
                    {
                        for (int col = 1; col < numCells; col++)
                        {
                          
                            if ((row + col) % 2 == 0)
                                graphics.FillRectangle(new SolidBrush(cellColor), col * cellSize, row * cellSize, cellSize, cellSize);
                        }
                    }

                    int numberCol = numCells - 1;
                    int numberRow = 65;

                for (int col = 1; col < numCells; col++)
                {
                    graphics.DrawString(Convert.ToChar(numberRow).ToString(), new Font("Arial", 20),
                                                   new SolidBrush(cellColor), col * cellSize + 20, 10);
                    numberRow++;

                }

                for (int row = 1; row < numCells; row++)
                    {
                        graphics.DrawString(Convert.ToString(numberCol), new Font("Arial", 20), 
                            new SolidBrush(cellColor), 10, row * cellSize + 20);
                        numberCol--;
                    }
                }

                return bitmap;
            }
        }
    }
