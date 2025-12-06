namespace LastWork
{
    partial class PaginaAtualizar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            cmbProdutos = new ComboBox();
            updateButton = new Button();
            label3 = new Label();
            textPreco = new TextBox();
            text = new Label();
            textQtd = new TextBox();
            label2 = new Label();
            textName = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 128, 0);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 99);
            panel1.TabIndex = 2;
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
            // cmbProdutos
            // 
            cmbProdutos.FormattingEnabled = true;
            cmbProdutos.Location = new Point(12, 162);
            cmbProdutos.Name = "cmbProdutos";
            cmbProdutos.Size = new Size(317, 23);
            cmbProdutos.TabIndex = 3;
            cmbProdutos.SelectedIndexChanged += cmbProdutos_SelectedIndexChanged;
            // 
            // updateButton
            // 
            updateButton.BackColor = Color.FromArgb(255, 128, 0);
            updateButton.FlatAppearance.BorderColor = Color.White;
            updateButton.FlatAppearance.BorderSize = 0;
            updateButton.FlatAppearance.MouseDownBackColor = Color.White;
            updateButton.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            updateButton.FlatStyle = FlatStyle.Flat;
            updateButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            updateButton.Location = new Point(518, 375);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(121, 29);
            updateButton.TabIndex = 15;
            updateButton.Text = "Atualizar";
            updateButton.UseVisualStyleBackColor = false;
            updateButton.Click += updateButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(412, 303);
            label3.Name = "label3";
            label3.Size = new Size(41, 19);
            label3.TabIndex = 14;
            label3.Text = "Valor";
            // 
            // textPreco
            // 
            textPreco.Location = new Point(412, 325);
            textPreco.Name = "textPreco";
            textPreco.Size = new Size(353, 23);
            textPreco.TabIndex = 13;
            // 
            // text
            // 
            text.AutoSize = true;
            text.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            text.Location = new Point(412, 225);
            text.Name = "text";
            text.Size = new Size(79, 19);
            text.TabIndex = 12;
            text.Text = "Quantidade";
            // 
            // textQtd
            // 
            textQtd.Location = new Point(412, 247);
            textQtd.Name = "textQtd";
            textQtd.Size = new Size(353, 23);
            textQtd.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(412, 140);
            label2.Name = "label2";
            label2.Size = new Size(47, 19);
            label2.TabIndex = 10;
            label2.Text = "Nome";
            // 
            // textName
            // 
            textName.Location = new Point(412, 162);
            textName.Name = "textName";
            textName.Size = new Size(353, 23);
            textName.TabIndex = 9;
            // 
            // PaginaAtualizar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(updateButton);
            Controls.Add(label3);
            Controls.Add(textPreco);
            Controls.Add(text);
            Controls.Add(textQtd);
            Controls.Add(label2);
            Controls.Add(textName);
            Controls.Add(cmbProdutos);
            Controls.Add(panel1);
            Name = "PaginaAtualizar";
            Text = "PaginaAtualizar";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private ComboBox cmbProdutos;
        private Button updateButton;
        private Label label3;
        private TextBox textPreco;
        private Label text;
        private TextBox textQtd;
        private Label label2;
        private TextBox textName;
    }
}