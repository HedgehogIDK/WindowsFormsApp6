using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        TextBox input;
        Button btn;
        Label output;

        public Form1()
        {
            InitializeComponent();

            input = new TextBox() { Location = new System.Drawing.Point(20, 20), Width = 150 };
            btn = new Button() { Location = new System.Drawing.Point(180, 20), Text = "Определить" };
            output = new Label() { Location = new System.Drawing.Point(20, 60), AutoSize = true };

            btn.Click += Btn_Click;

            this.Controls.Add(input);
            this.Controls.Add(btn);
            this.Controls.Add(output);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            if (DateTime.TryParse(input.Text, out DateTime date))
            {
                string[] days = { "Воскресенье", "Понедельник", "Вторник", "Среда",
                                  "Четверг", "Пятница", "Суббота" };
                output.Text = $"День недели: {days[(int)date.DayOfWeek]}";
            }
            else
            {
                MessageBox.Show("Неверный формат даты! Используйте ГГГГ-ММ-ДД или ДД.ММ.ГГГГ.");
            }
        }
    }
}
