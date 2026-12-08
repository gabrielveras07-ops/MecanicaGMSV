namespace SistemaMecanica_GMDSV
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
            txtLogin = new Label();
            txtSenha = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            btnEntrar = new Button();
            SuspendLayout();
            // 
            // txtLogin
            // 
            txtLogin.AutoSize = true;
            txtLogin.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtLogin.Location = new Point(66, 61);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(47, 17);
            txtLogin.TabIndex = 0;
            txtLogin.Text = "Login:";
            // 
            // txtSenha
            // 
            txtSenha.AutoSize = true;
            txtSenha.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtSenha.Location = new Point(66, 111);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(49, 17);
            txtSenha.TabIndex = 1;
            txtSenha.Text = "Senha:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(135, 58);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(164, 23);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(135, 108);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(164, 23);
            textBox2.TabIndex = 3;
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(156, 180);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(88, 23);
            btnEntrar.TabIndex = 4;
            btnEntrar.Text = "Cadastra-se";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(862, 526);
            Controls.Add(btnEntrar);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(txtSenha);
            Controls.Add(txtLogin);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtLogin;
        private Label txtSenha;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button btnEntrar;
    }
}
