namespace LastWork
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            addButton = new Button();
            deleteButton = new Button();
            updateButton = new Button();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 128, 0);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 99);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 35);
            label1.Name = "label1";
            label1.Size = new Size(300, 31);
            label1.TabIndex = 0;
            label1.Text = "Maldivas Supermercado\r\n";
            // 
            // addButton
            // 
            addButton.BackColor = Color.FromArgb(255, 128, 0);
            addButton.FlatAppearance.BorderColor = Color.White;
            addButton.FlatAppearance.BorderSize = 0;
            addButton.FlatAppearance.MouseDownBackColor = Color.White;
            addButton.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addButton.Location = new Point(552, 148);
            addButton.Name = "addButton";
            addButton.Size = new Size(160, 42);
            addButton.TabIndex = 1;
            addButton.Text = "Cadastrar produto";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.FromArgb(255, 128, 0);
            deleteButton.FlatAppearance.BorderColor = Color.White;
            deleteButton.FlatAppearance.BorderSize = 0;
            deleteButton.FlatAppearance.MouseDownBackColor = Color.White;
            deleteButton.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deleteButton.Location = new Point(552, 251);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(160, 39);
            deleteButton.TabIndex = 2;
            deleteButton.Text = "Deletar produto";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // updateButton
            // 
            updateButton.BackColor = Color.FromArgb(255, 128, 0);
            updateButton.FlatAppearance.BorderColor = Color.White;
            updateButton.FlatAppearance.BorderSize = 0;
            updateButton.FlatAppearance.MouseDownBackColor = Color.White;
            updateButton.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            updateButton.FlatStyle = FlatStyle.Flat;
            updateButton.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updateButton.Location = new Point(552, 351);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(160, 39);
            updateButton.TabIndex = 3;
            updateButton.Text = "Alterar produto";
            updateButton.UseVisualStyleBackColor = false;
            updateButton.Click += updateButton_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(255, 128, 0);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(25, 148);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(459, 242);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(updateButton);
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button addButton;
        private Button deleteButton;
        private Button updateButton;
        private DataGridView dataGridView1;
    }
}
