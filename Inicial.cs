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
    public partial class Inicial : Form
    {
        public Inicial()
        {
            InitializeComponent();
            atualizar();
        }

        public void atualizar()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = FilmeRepository.listar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Cadastro form = new Cadastro();

            form.ShowDialog();
            atualizar();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Filme filme = dataGridView1.SelectedRows[0].DataBoundItem as Filme;
            FilmeRepository.removeFilme(filme.Id);
            atualizar();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Filme filme = dataGridView1.SelectedRows[0].DataBoundItem as Filme;
            Editar edit = new Editar(filme);
            edit.ShowDialog();
            atualizar();
        }
    }
}
