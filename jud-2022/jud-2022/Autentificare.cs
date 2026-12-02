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
    public partial class Autentificare : Form
    {
        public Autentificare()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnContNou_Click(object sender, EventArgs e)
        {
            Inregistrare f = new Inregistrare();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
    }
}
