using System;
using System.Windows.Forms;

namespace Лаба_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Кнопка перехода на вторую форму
        private void btnGoToSecond_Click(object sender, EventArgs e)
        {
            Form2 secondForm = new Form2();
            secondForm.Show(); // Показываем вторую форму
            this.Hide();       // Скрываем первую
        }

        // Кнопка показа сообщения
        private void btnShowMessage_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Привет из первой формы!", "Сообщение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}