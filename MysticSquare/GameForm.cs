using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MysticSquare.Properties;

namespace MysticSquare
{
    public partial class GameForm : Form
    {
        StartGame startForm;
        PictureBoxSliding[,] pics = new PictureBoxSliding[4, 4];
        List<Bitmap> bmps = new List<Bitmap>();
        Bitmap lastImg;
        DateTime startTime;

        public GameForm(StartGame s)
        {
            startForm = s;
            InitializeComponent();
        }

        public class PictureBoxSliding : PictureBox
        {
            public int trueX, trueY, curX, curY;
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            ClientSize = new Size(1200, 1200);
            var rnd = new Random();

            // Загрузка 16 изображений (_0 ... _15)
            for (int i = 0; i < 16; i++)
                bmps.Add((Bitmap)Resources.ResourceManager.GetObject("_" + i));

            lastImg = bmps[15];
            bmps.RemoveAt(15);

            // Создание сетки 4x4
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    pics[x, y] = new PictureBoxSliding
                    {
                        Size = new Size(300, 300),
                        Location = new Point(x * 300, y * 300),
                        curX = x,
                        curY = y,
                        trueX = x,
                        trueY = y,
                        SizeMode = PictureBoxSizeMode.StretchImage
                    };
                    pics[x, y].MouseDown += Pic_Click;
                    Controls.Add(pics[x, y]);
                }
            }

            // Перемешивание
            var positions = new List<Point>();
            for (int i = 0; i < 16; i++) positions.Add(new Point(i % 4, i / 4));

            int num = 1;
            //for (int y = 0; y < 4; y++)
            //{
            //    for (int x = 0; x < 4 && (x != 3 || y != 3); x++)
            //    {
            //        int idx = rnd.Next(16 - num);
            //        pics[x, y].Image = bmps[idx];
            //       pics[x, y].trueX = positions[idx].X;
            //        pics[x, y].trueY = positions[idx].Y;
            //        bmps.RemoveAt(idx);
            //        positions.RemoveAt(idx);
            //        num++;
            //    }
            //}

            //pics[3, 3].Image = null;
            //pics[3, 3].Tag = "Empty";
            for (int i = 0; i < 16; i++)
            {
                int x = i % 4, y = i / 4;
                pics[x, y].Image = (Bitmap)Resources.ResourceManager.GetObject("_" + i);
                pics[x, y].trueX = x; pics[x, y].trueY = y;
                pics[x, y].curX = x; pics[x, y].curY = y;
            }
            // Пустая клетка в конце
            pics[3, 3].Image = null;
            pics[3, 3].Tag = "Sliding";
        startTime = DateTime.Now;
        }

        private void Pic_Click(object sender, MouseEventArgs e)
        {
            var pic = (PictureBoxSliding)sender;
            if (pic.Tag != null) return;

            int x = pic.curX, y = pic.curY;
            PictureBoxSliding empty = null;

            // Поиск пустой клетки рядом
            if (x > 0 && pics[x - 1, y].Tag != null) empty = pics[x - 1, y];
            else if (x < 3 && pics[x + 1, y].Tag != null) empty = pics[x + 1, y];
            else if (y > 0 && pics[x, y - 1].Tag != null) empty = pics[x, y - 1];
            else if (y < 3 && pics[x, y + 1].Tag != null) empty = pics[x, y + 1];

            if (empty != null)
            {
                // Обмен позиций
                var tempLoc = pic.Location;
                pic.Location = empty.Location;
                empty.Location = tempLoc;

                int tempCurX = pic.curX, tempCurY = pic.curY;
                pic.curX = empty.curX; pic.curY = empty.curY;
                empty.curX = tempCurX; empty.curY = tempCurY;

                pics[empty.curX, empty.curY] = empty;
                pics[pic.curX, pic.curY] = pic;

                CheckWin();
            }
        }

        private void CheckWin()
        {
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (pics[x, y].trueX != pics[x, y].curX ||
                        pics[x, y].trueY != pics[x, y].curY)
                        return;
                }
            }
            // Победа!
            var elapsed = DateTime.Now - startTime;
            MessageBox.Show("Победа!");
            File.AppendAllText("stats.txt",
                $"Победа {startForm.playerName} {elapsed}\n");

            // П.6: Показ последнего изображения
            pics[3, 3].Image = lastImg;
            pics[3, 3].Tag = null;
        }

        private void GameForm_FormClosed(object sender, FormClosedEventArgs e) =>
            startForm.Show();
    }
}