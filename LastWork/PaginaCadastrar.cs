using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LastWork
{
    public partial class PaginaCadastrar : Form
    {
        public PaginaCadastrar()
        {
            InitializeComponent();
        }

        private void PaginaCadastrar_Load(object sender, EventArgs e)
        {

        }

        private void addButton_Click(object sender, EventArgs e)
        {

            Produto p = new Produto()
            {
                Id = Banco.Produtos.Count + 1,
                Nome = textName.Text,
                Preco = double.Parse(textPreco.Text),
                Quantidade = int.Parse(textQtd.Text)
            };

            Banco.Produtos.Add(p);
            MessageBox.Show("Produto adicionado!");
            Close();

        }
    }
}
