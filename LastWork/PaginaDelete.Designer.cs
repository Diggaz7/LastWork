namespace LastWork
{
    partial class PaginaDelete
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
            textID = new TextBox();
            label2 = new Label();
            deleteButton = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 128, 0);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 0);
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
            // textID
            // 
            textID.Location = new Point(57, 187);
            textID.Name = "textID";
            textID.Size = new Size(400, 23);
            textID.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(57, 165);
            label2.Name = "label2";
            label2.Size = new Size(74, 19);
            label2.TabIndex = 3;
            label2.Text = "Insira o ID";
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.FromArgb(255, 128, 0);
            deleteButton.FlatAppearance.BorderColor = Color.White;
            deleteButton.FlatAppearance.BorderSize = 0;
            deleteButton.FlatAppearance.MouseDownBackColor = Color.White;
            deleteButton.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deleteButton.Location = new Point(192, 235);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(121, 29);
            deleteButton.TabIndex = 9;
            deleteButton.Text = "Deletar produto";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // PaginaDelete
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(deleteButton);
            Controls.Add(label2);
            Controls.Add(textID);
            Controls.Add(panel1);
            Name = "PaginaDelete";
            Text = "PaginaDelete";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textID;
        private Label label2;
        private Button deleteButton;
    }
}