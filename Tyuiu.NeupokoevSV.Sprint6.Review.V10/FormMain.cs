using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.NeupokoevSV.Sprint6.Review.V10.Lib;
namespace Tyuiu.NeupokoevSV.Sprint6.Review.V10
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonDone_NSV_Click(object sender, EventArgs e)
        {
            int row = Convert.ToInt32(textBoxWeightMtrx_NSV.Text);
            int column = Convert.ToInt32(textBoxLengMtrx_NSV.Text);

            int startRnd = Convert.ToInt32(textBoxStartRnd_NSV.Text);
            int stopRnd = Convert.ToInt32(textBoxStopRnd_NSV.Text);

            int[,] array = new int[row, column];
            Random rnd = new Random();

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    array[i, j] = rnd.Next(startRnd, stopRnd);
                }
            }

            for (int i = 0; i < row; i++)
            {
                for (int j = 1; j < column; j += 2)
                {
                    int prevValue = array[i, j - 1];
                    array[i, j] = (int)Math.Pow(prevValue, 3);
                }
            }
            dataGridViewMatrix_NSV.ColumnCount = column;
            dataGridViewMatrix_NSV.RowCount = row;

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j++)
                {
                    dataGridViewMatrix_NSV.Rows[i].Cells[j].Value = array[i, j];
                }
            }
            int c = Convert.ToInt32(textBoxSelectColumn_NSV.Text);
            int k = Convert.ToInt32(textBoxStartColumn_NSV.Text);
            int l = Convert.ToInt32(textBoxStopColumn_NSV.Text);
            int result = ds.GetMatrix(array, c, k, l);
            textBoxRes_NSV.Text = Convert.ToString(result);
        }
    }
}
