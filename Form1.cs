using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prKol_ind3_Evsyukov_WF
{
    public partial class Form1 : Form
    {
        Vector3D vectorA;
        Vector3D vectorB;

        public Form1()
        {
            InitializeComponent();
        }

        private Vector3D GetVector(TextBox tx, TextBox ty, TextBox tz)
        {
            if (double.TryParse(tx.Text, out double x) &&
                double.TryParse(ty.Text, out double y) &&
                double.TryParse(tz.Text, out double z))
            {
                return new Vector3D(x, y, z);
            }
            return null;
        }

        private void textBox_x_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label_Vector_A_Click(object sender, EventArgs e)
        {

        }

        private void textBox_y_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_z_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_AddVectorA_Click(object sender, EventArgs e)
        {
            vectorA = GetVector(textBox_x, textBox_y, textBox_z);
            if (vectorA != null) label_Vector_A.Text = "Вектор А: " + vectorA.ToString();
            else
            {
                MessageBox.Show("Введите корректные числа для вектора А");
                return;
            }
        }

        private void label4_Vector_B_Click(object sender, EventArgs e)
        {

        }

        private void textBox_x_b_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_y_b_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_z_b_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_AddVectorB_Click(object sender, EventArgs e)
        {
            vectorB = GetVector(textBox_x_b, textBox_y_b, textBox_z_b);
            if (vectorB != null) label4_Vector_B.Text = "Вектор B = " + vectorB.ToString();
            else
            {
                MessageBox.Show("Введите корректные числа для вектора B");
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (vectorA == null || vectorB == null)
            {
                MessageBox.Show("Сначала добавьте оба вектора!");
                return;
            }
            Vector3D result = vectorA.Add(vectorB);
            textBox_Result.Text = $"Сумма: {result}";
        }

        private void button_Sum_Click(object sender, EventArgs e)
        {
            try
            {
                double dot = vectorA.DotProduct(vectorB);
                textBox_Result.Text = $"Скалярное произведение: {dot:F2}";
            }
            catch { MessageBox.Show("Ошибка расчёта"); }
        }

        private void button_Sub_Click(object sender, EventArgs e)
        {
            if (vectorA == null || vectorB == null)
            {
                MessageBox.Show("Сначала добавьте оба вектора!");
                return;
            }
            Vector3D result = vectorA.Sub(vectorB);
            textBox_Result.Text = $"Разность: {result}";
        }

        private void button_Cosinus_Click(object sender, EventArgs e)
        {
            if (vectorA == null || vectorB == null)
            {
                MessageBox.Show("Векторы не заданы!");
                return;
            }
            try
            {
                double cos = vectorA.Cosine(vectorB);
                textBox_Result.Text = $"Косинус угла: {cos:F4}";
            }
            catch { MessageBox.Show("Ошибка при расчёте косинуса"); }
        }

        private void button_Length_Click(object sender, EventArgs e)
        {
            if (vectorA == null || vectorB == null)
            {
                MessageBox.Show("Векторы не заданы!");
                return;
            }
            double lenA = vectorA.Length();
            double lenB = vectorB.Length();
            textBox_Result.Text = $"Длина A: {lenA:F2};  Длина B: {lenB:F2}";
        }
    }
}
