using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace TowersH
{
    public partial class Form1 : Form
    {
        private List<int> moves;
        private int diskCount;
        private int moveIndex;
        private int moveCount;
        public Form1()
        {
            InitializeComponent();
            label2.AutoSize = false;
            label2.Paint += Label2_Paint;
            label3.AutoSize = false;
            label3.Paint += Label3_Paint;
            label4.AutoSize = false;
            label4.Paint += Label4_Paint;
            moveCount = 0;
            label1.Text = "Введите количество колец \t в значении от 3 до 8:";
            label2.Text = "Стержень A";
            label3.Text = "Стержень В";
            label4.Text = "Стержень С";

            listBox1.DrawItem += listBox1_DrawItem;
            listBox2.DrawItem += listBox2_DrawItem;
            listBox3.DrawItem += listBox3_DrawItem;

            listBox1.DrawMode = DrawMode.OwnerDrawFixed;
            listBox2.DrawMode = DrawMode.OwnerDrawFixed;
            listBox3.DrawMode = DrawMode.OwnerDrawFixed;


            for (int i = 1; i <= 8; i++)
            {
                listBox1.Items.Add(i);
            }
            for (int i = 1; i <= 8; i++)
            {
                listBox2.Items.Add(i);
            }
            for (int i = 1; i <= 8; i++)
            {
                listBox3.Items.Add(i);
            }
            


        }
        private void Label2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(this.BackColor);
            e.Graphics.RotateTransform(-90);
            SizeF textSize = e.Graphics.MeasureString(label2.Text, label2.Font);
            label2.Width = (int)textSize.Height + 2;
            label2.Height = (int)textSize.Width + 2;
            e.Graphics.TranslateTransform(-label2.Height / 2, label2.Width / 2);
            e.Graphics.DrawString(label2.Text, label2.Font, Brushes.Black, -(textSize.Width / 2), -(textSize.Height / 2));
        }
        private void Label3_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(this.BackColor);
            e.Graphics.RotateTransform(-90);
            SizeF textSize = e.Graphics.MeasureString(label3.Text, label3.Font);
            label3.Width = (int)textSize.Height + 2;
            label3.Height = (int)textSize.Width + 2;
            e.Graphics.TranslateTransform(-label3.Height / 2, label3.Width / 2);
            e.Graphics.DrawString(label3.Text, label3.Font, Brushes.Black, -(textSize.Width / 2), -(textSize.Height / 2));
        }
        private void Label4_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(this.BackColor);
            e.Graphics.RotateTransform(-90);
            SizeF textSize = e.Graphics.MeasureString(label4.Text, label4.Font);
            label4.Width = (int)textSize.Height + 2;
            label4.Height = (int)textSize.Width + 2;
            e.Graphics.TranslateTransform(-label4.Height / 2, label4.Width / 2);
            e.Graphics.DrawString(label4.Text, label4.Font, Brushes.Black, -(textSize.Width / 2), -(textSize.Height / 2));
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
      

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(numericUpDown1.Text, out int count))
            {
                if (count >= 3 && count <= 8)
                {
                    InitTowers(count);
                    StartVisual();
                }
                else
                {
                    MessageBox.Show("Пожалуйста, введите число от 3 до 8.");
                }
            }

            moveCount = 0;



        }

        private void InitTowers(int count)
        {
            diskCount = count;
            moves = new List<int>();
            moveIndex = 0;

            // Очистка списков
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();

            // Заполняем listBox1 столб A
            for (int i = diskCount; i >= 1; i--)
            {
                listBox1.Items.Add(i);
            }
        }
        private void listBox1_DrawItem(object sender, DrawItemEventArgs e)
        {

            DrawRectangle(sender, e);

        }
        private void DrawRectangle(object sender, DrawItemEventArgs e)
        {
            ListBox listBox = (ListBox)sender;

            // Отрисовываем элемент списка только если это не индекс -1 (нет выделенного элемента)
            if (e.Index != -1)
            {
                // Получаем номер элемента в ListBox
                int number = Convert.ToInt32(listBox.Items[e.Index]);

                // Определяем размеры прямоугольника на основе числа
                int width = number * 7;
                int height = number * 2;

                // Создаем прямоугольник
                Rectangle rectangle = new Rectangle(e.Bounds.Left, e.Bounds.Top, width, height);

                // Заполняем прямоугольник цветом (можете настроить по своему вкусу)
                e.Graphics.FillRectangle(Brushes.BlueViolet, rectangle);

                // Рисуем границу прямоугольника
                e.Graphics.DrawRectangle(Pens.Black, rectangle);

                // Наносим текст на прямоугольник (можете добавить какую-то дополнительную информацию)
                string text = $" {number}";
                e.Graphics.DrawString(text, Font, Brushes.White, rectangle);
            }
        }
        private void StartVisual()
        {
            Solve(diskCount, 1, 3, 2);
            moveIndex = 0;
            timer1.Interval = 800; // задержка в миллисекундах
            timer1.Start();
        }
        private void DiskMove(int source, int target)
        {

            ListBox sourceList = ListBoxI(source);
            ListBox targetList = ListBoxI(target);

            // Выполняем перемещение 
            int disk = (int)sourceList.Items[sourceList.Items.Count - 1];
            sourceList.Items.RemoveAt(sourceList.Items.Count - 1);
            targetList.Items.Add(disk);
            moveCount++;

            listBox4.Items.Add($" {moveCount}: Перемещение диск с {TowerName(source)} на {TowerName(target)}");
            listBox4.SelectedIndex = listBox4.Items.Count - 1;
            listBox4.Refresh();


            Thread.Sleep(500);
        }

        private void Solve(int n, int source, int target, int auxiliary)
        {
            if (n > 0)
            {
                Solve(n - 1, source, auxiliary, target);

                moves.Add(source); // Перемещение диска 
                moves.Add(target); //В стержень
                moves.Add(-1); //окончание перемещения

                Solve(n - 1, auxiliary, target, source);
            }
        }
        private ListBox ListBoxI(int index)
        {
            switch (index)
            {
                case 1:
                    return listBox1;
                case 2:
                    return listBox2;
                case 3:
                    return listBox3;
                default:
                    throw new ArgumentException("Неверный индекс столба.");
            }
        }
        private string TowerName(int index)
        {
            switch (index)
            {
                case 1:
                    return "A";
                case 2:
                    return "B";
                case 3:
                    return "C";
                default:
                    throw new ArgumentException("Неверный индекс столба.");
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (moveIndex < moves.Count)
            {
                int source = moves[moveIndex];
                int target = moves[moveIndex + 1];
                moveIndex += 3;

                // Выполняем перемещение диска
                DiskMove(source, target);
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Завершено.");
                moveCount = 0;
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_DrawItem(object sender, DrawItemEventArgs e)

        {
            DrawRectangle(sender, e);

        }

        private void listBox3_DrawItem(object sender, DrawItemEventArgs e)

        {
            DrawRectangle(sender, e);

        }

    }
}
