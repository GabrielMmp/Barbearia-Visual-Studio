using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Barbearia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Txt1_TextChanged(object sender, EventArgs e)
        {

            {
            }
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
     
          
         DateTime dataSelecionada = monthCalendar1.SelectionStart;

            
            if (dataSelecionada.DayOfWeek == DayOfWeek.Saturday || dataSelecionada.DayOfWeek == DayOfWeek.Sunday)
            {
                MessageBox.Show("A data selecionada não atendemos");
            }
            else
            {
                MessageBox.Show("A data selecionada é um dia útil");
            }
        }

        private void rdb1_CheckedChanged(object sender, EventArgs e)
        {
            {
                label4.Text = "Número cartão:";
                label5.Text = "Agencia:";
                
            }
        }

        private void rdb2_CheckedChanged(object sender, EventArgs e)
        {
            label4.Text = "Chave Pix:";
            label5.Text = "Observação:";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Agendamento Finalizado. Obrigado!");
            txt1.Text = "";
            txt2.Text = "";
        }
    }
}
    
