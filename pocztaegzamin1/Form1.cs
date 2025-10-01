using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pocztaegzamin1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void zatwierdz_Click(object sender, EventArgs e)
        {
            if (kodpocztowy.Text.Length > 5 || kodpocztowy.Text.Length<5)
            {
                alert.Text = "Nie prawidłowa liczba cyfr w kodzie pocztowym";

            }else alert.Text = "Kod pocztowy prawidłowy";


        }

        private void cena_Click(object sender, EventArgs e)
        {
            if(pocztowka.Checked)
            {
                cenalabel.Text = $"Cena 1zł ";
            }
            if(list.Checked)
            {
                cenalabel.Text = $"Cena 1,5zł ";
            }
            if(paczka.Checked)
            {
                cenalabel.Text = $"Cena 10zł ";
            }
        }
    }
}
