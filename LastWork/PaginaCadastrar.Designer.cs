namespace LastWork
{
    partial class PaginaCadastrar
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
            textName = new TextBox();
            label2 = new Label();
            textQtd = new TextBox();
            text = new Label();
            textPreco = new TextBox();
            label3 = new Label();
            addButton = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 128, 0);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 99);
            panel1.TabIndex = 1;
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
            // textName
            // 
            textName.Location = new Point(59, 175);
            textName.Name = "textName";
            textName.Size = new Size(353, 23);
            textName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(59, 153);
            label2.Name = "label2";
            label2.Size = new Size(47, 19);
            label2.TabIndex = 3;
            label2.Text = "Nome";
            // 
            // textQtd
            // 
            textQtd.Location = new Point(59, 260);
            textQtd.Name = "textQtd";
            textQtd.Size = new Size(353, 23);
            textQtd.TabIndex = 4;
            // 
            // text
            // 
            text.AutoSize = true;
            text.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            text.Location = new Point(59, 238);
            text.Name = "text";
            text.Size = new Size(79, 19);
            text.TabIndex = 5;
            text.Text = "Quantidade";
            // 
            // textPreco
            // 
            textPreco.Location = new Point(59, 338);
            textPreco.Name = "textPreco";
            textPreco.Size = new Size(353, 23);
            textPreco.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(59, 316);
            label3.Name = "label3";
            label3.Size = new Size(41, 19);
            label3.TabIndex = 7;
            label3.Text = "Valor";
            // 
            // addButton
            // 
            addButton.BackColor = Color.FromArgb(255, 128, 0);
            addButton.FlatAppearance.BorderColor = Color.White;
            addButton.FlatAppearance.BorderSize = 0;
            addButton.FlatAppearance.MouseDownBackColor = Color.White;
            addButton.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addButton.Location = new Point(165, 388);
            addButton.Name = "addButton";
            addButton.Size = new Size(121, 29);
            addButton.TabIndex = 8;
            addButton.Text = "Adicionar ";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // PaginaCadastrar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(801, 450);
            Controls.Add(addButton);
            Controls.Add(label3);
            Controls.Add(textPreco);
            Controls.Add(text);
            Controls.Add(textQtd);
            Controls.Add(label2);
            Controls.Add(textName);
            Controls.Add(panel1);
            Name = "PaginaCadastrar";
            Text = "PaginaCadastrar";
            Load += PaginaCadastrar_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textName;
        private Label label2;
        private TextBox textQtd;
        private Label text;
        private TextBox textPreco;
        private Label label3;
        private Button addButton;
    }
}