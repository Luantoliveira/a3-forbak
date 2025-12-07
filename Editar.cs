using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto
{
    public partial class Editar : Form
    {
        private Filme filme;

        public Editar(Filme filme = null)
        {
            InitializeComponent();
            this.filme = filme;

            textBox1.Text = filme.Nome;
            textBox2.Text = filme.Data;
            textBox3.Text = filme.Review;
            textBox4.Text = filme.Personagens;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FilmeRepository.editar(filme.Id, textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
            Close();

        }
    }
}
