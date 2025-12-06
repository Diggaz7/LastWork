namespace LastWork
{
    public partial class Form1 : Form
    {

        private void UpdateGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Banco.Produtos;


        }

        public Form1()
        {
            InitializeComponent();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {

            new PaginaDelete().ShowDialog();
            UpdateGrid();

        }

        private void updateButton_Click(object sender, EventArgs e)
        {

            new PaginaAtualizar().ShowDialog();
            UpdateGrid();

        }

        private void addButton_Click(object sender, EventArgs e)
        {
            new PaginaCadastrar().ShowDialog();
            UpdateGrid();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


    }

}
