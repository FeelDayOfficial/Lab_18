using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab_18
{
    public partial class Form1 : Form
    {
        double[] oneDArray;
        double[,] twoDArray;
        double intervalMin = 1;
        double intervalMax = 3;

        public Form1()
        {
            InitializeComponent();

            oneDArray = new double[] { -2.5, 4.2, -1.1, 0.5, 2.7, -3.3, 1.9 };

            twoDArray = new double[,]
            {
                { 1.5, 2.2, 3.1 },
                { 4.0, 5.5, 6.3 },
                { 7.1, 8.2, 9.4 }
            };
        }

        private void buttonShow1D_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text = "Одновимірний масив:\r\n" + string.Join("\t", oneDArray);
        }

        private void buttonCalc1D_Click(object sender, EventArgs e)
        {
            int maxIndex = 0;
            double maxAbs = Math.Abs(oneDArray[0]);
            for (int i = 1; i < oneDArray.Length; i++)
            {
                if (Math.Abs(oneDArray[i]) > maxAbs)
                {
                    maxAbs = Math.Abs(oneDArray[i]);
                    maxIndex = i;
                }
            }

            int firstPosIndex = Array.FindIndex(oneDArray, x => x > 0);
            double sumAfterFirstPos = 0;
            if (firstPosIndex >= 0)
            {
                for (int i = firstPosIndex + 1; i < oneDArray.Length; i++)
                    sumAfterFirstPos += oneDArray[i];
            }

            var inInterval = oneDArray.Where(x =>
            {
                int intPart = (int)x;
                return intPart >= intervalMin && intPart <= intervalMax;
            }).ToArray();

            var notInInterval = oneDArray.Except(inInterval).ToArray();

            oneDArray = inInterval.Concat(notInInterval).ToArray();

            textBoxOutput.Text = $"Номер максимального за модулем елемента: {maxIndex}\r\n";
            textBoxOutput.Text += $"Сума елементів після першого додатнього: {sumAfterFirstPos}\r\n";
            textBoxOutput.Text += "Масив після перетворення:\r\n";
            textBoxOutput.Text += string.Join("\t", oneDArray);
        }

        private void buttonShow2D_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text = "Двовимірний масив:\r\n";
            int rows = twoDArray.GetLength(0);
            int cols = twoDArray.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    textBoxOutput.Text += twoDArray[i, j] + "\t";
                textBoxOutput.Text += "\r\n";
            }
        }

        private void buttonCalc2D_Click(object sender, EventArgs e)
        {
            int rows = twoDArray.GetLength(0);
            int cols = twoDArray.GetLength(1);

            double sumCorners = twoDArray[0, 0] + twoDArray[rows - 1, cols - 1];

            double avgCorners = (twoDArray[0, 0] + twoDArray[0, cols - 1] +
                                 twoDArray[rows - 1, 0] + twoDArray[rows - 1, cols - 1]) / 4.0;

            textBoxOutput.Text = $"Сума верхній лівий + нижній правий: {sumCorners}\r\n";
            textBoxOutput.Text += $"Середнє арифметичне чотирьох кутів: {avgCorners}\r\n";
            textBoxOutput.Text += "Двовимірний масив:\r\n";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    textBoxOutput.Text += twoDArray[i, j] + "\t";
                textBoxOutput.Text += "\r\n";
            }
        }
    }
}