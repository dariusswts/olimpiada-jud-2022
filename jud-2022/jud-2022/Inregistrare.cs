using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace jud_2022
{
    public partial class Inregistrare : Form
    {
        public Inregistrare()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSalvare_Click(object sender, EventArgs e)
        {
            if (txtParola.Text.Length < 6)
            {
                MessageBox.Show("Parola trebuie sa aiba minimum 6 caractere!");
            }
            else if (txtParola.Text != txtConfirmare.Text)
            {
                MessageBox.Show("Parolele nu coincid!");
            }
            else
            {
                MessageBox.Show("Parola este valida!");
            }
        }
    }
}
