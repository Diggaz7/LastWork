using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LastWork
{
    public partial class PaginaAtualizar : Form
    {
        public PaginaAtualizar()
        {
            InitializeComponent();
            cmbProdutos.DataSource = null;
            cmbProdutos.DataSource = Banco.Produtos;
            cmbProdutos.DisplayMember = "Nome";
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (cmbProdutos.SelectedItem == null)
                return;
            Produto p = (Produto)cmbProdutos.SelectedItem;

            p.Nome = textName.Text;
            p.Preco = double.Parse(textPreco.Text);
            p.Quantidade = int.Parse(textQtd.Text);

            MessageBox.Show("Produto atualizado!");
            Close();

        }

        private void cmbProdutos_SelectedIndexChanged(object sender, EventArgs e)
        {

            Produto p = (Produto)cmbProdutos.SelectedItem;
            textName.Text = p.Nome;
            textPreco.Text = p.Preco.ToString();
            textQtd.Text = p.Quantidade.ToString();

        }
    }
}
