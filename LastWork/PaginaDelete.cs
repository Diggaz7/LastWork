using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LastWork
{
    public partial class PaginaDelete : Form
    {
        public PaginaDelete()
        {
            InitializeComponent();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        
        {
            int id = int.Parse(textID.Text);
            var produto = Banco.Produtos.FirstOrDefault(p => p.Id == id);

            if (produto != null)
            {
                Banco.Produtos.Remove(produto);
                MessageBox.Show("Produto excluído!");
                Close();
            }
            else
            {
                MessageBox.Show("ID não encontrado");
            }
        }
    }
}

