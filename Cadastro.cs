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
    public partial class Cadastro : Form
    {
    
        public Cadastro()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            String nome = textBox1.Text;
            String data = textBox2.Text;
            String review = textBox3.Text;
            String personagens = textBox4.Text;

            Filme filme = new Filme();
            filme.Nome = nome;
            filme.Personagens = personagens;
            filme.Review = review;
            filme.Data = data;

            FilmeRepository.addFilme(filme);
            Close();
        }
    }
}
