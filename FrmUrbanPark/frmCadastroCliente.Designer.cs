namespace FrmUrbanPark
{
    partial class frmCadastroCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadastroCliente));
            txtNome = new TextBox();
            lblNome = new Label();
            lblCpf = new Label();
            txtCpf = new TextBox();
            lblTelefone = new Label();
            txtTelefone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblDataCadastro = new Label();
            btnCancelar = new Button();
            btnCadastrarCliente = new Button();
            dtCadastro = new DateTimePicker();
            grpCadastro = new GroupBox();
            picLogo = new PictureBox();
            grpCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(63, 41);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(165, 23);
            txtNome.TabIndex = 4;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(9, 41);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(49, 20);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome:";
            // 
            // lblCpf
            // 
            lblCpf.AutoSize = true;
            lblCpf.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            lblCpf.Location = new Point(259, 43);
            lblCpf.Name = "lblCpf";
            lblCpf.Size = new Size(39, 20);
            lblCpf.TabIndex = 6;
            lblCpf.Text = "CPF:";
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(313, 41);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(109, 23);
            txtCpf.TabIndex = 7;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            lblTelefone.Location = new Point(9, 83);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(66, 20);
            lblTelefone.TabIndex = 8;
            lblTelefone.Text = "Telefone:";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(81, 84);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(88, 23);
            txtTelefone.TabIndex = 9;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            lblEmail.Location = new Point(213, 87);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(53, 20);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "E-mail:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(283, 88);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(220, 23);
            txtEmail.TabIndex = 11;
            // 
            // lblDataCadastro
            // 
            lblDataCadastro.AutoSize = true;
            lblDataCadastro.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            lblDataCadastro.Location = new Point(89, 147);
            lblDataCadastro.Name = "lblDataCadastro";
            lblDataCadastro.Size = new Size(118, 20);
            lblDataCadastro.TabIndex = 13;
            lblDataCadastro.Text = "Data de Cadastro:";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(242, 242, 242);
            btnCancelar.Font = new Font("Segoe UI", 9.75F);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(430, 359);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(93, 34);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnCadastrarCliente
            // 
            btnCadastrarCliente.BackColor = Color.ForestGreen;
            btnCadastrarCliente.FlatAppearance.BorderColor = Color.Lime;
            btnCadastrarCliente.FlatAppearance.BorderSize = 15;
            btnCadastrarCliente.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrarCliente.ForeColor = Color.White;
            btnCadastrarCliente.Image = (Image)resources.GetObject("btnCadastrarCliente.Image");
            btnCadastrarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            btnCadastrarCliente.Location = new Point(310, 359);
            btnCadastrarCliente.Name = "btnCadastrarCliente";
            btnCadastrarCliente.Size = new Size(98, 34);
            btnCadastrarCliente.TabIndex = 14;
            btnCadastrarCliente.Text = "Cadastrar";
            btnCadastrarCliente.TextAlign = ContentAlignment.MiddleRight;
            btnCadastrarCliente.UseVisualStyleBackColor = false;
            btnCadastrarCliente.Click += btnCadastrarCliente_Click;
            // 
            // dtCadastro
            // 
            dtCadastro.CalendarFont = new Font("Arial Narrow", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtCadastro.Font = new Font("Arial Narrow", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtCadastro.Format = DateTimePickerFormat.Custom;
            dtCadastro.Location = new Point(213, 147);
            dtCadastro.Name = "dtCadastro";
            dtCadastro.Size = new Size(91, 25);
            dtCadastro.TabIndex = 16;
            dtCadastro.Value = new DateTime(2026, 11, 26, 11, 7, 11, 0);
            // 
            // grpCadastro
            // 
            grpCadastro.Controls.Add(txtEmail);
            grpCadastro.Controls.Add(txtNome);
            grpCadastro.Controls.Add(dtCadastro);
            grpCadastro.Controls.Add(lblNome);
            grpCadastro.Controls.Add(lblCpf);
            grpCadastro.Controls.Add(txtCpf);
            grpCadastro.Controls.Add(lblDataCadastro);
            grpCadastro.Controls.Add(lblTelefone);
            grpCadastro.Controls.Add(txtTelefone);
            grpCadastro.Controls.Add(lblEmail);
            grpCadastro.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCadastro.Location = new Point(12, 127);
            grpCadastro.Name = "grpCadastro";
            grpCadastro.Size = new Size(510, 213);
            grpCadastro.TabIndex = 18;
            grpCadastro.TabStop = false;
            grpCadastro.Text = "Cadastro de Cliente:";
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Dock = DockStyle.Top;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(0, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(647, 121);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 17;
            picLogo.TabStop = false;
            // 
            // frmCadastroCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(647, 435);
            Controls.Add(picLogo);
            Controls.Add(grpCadastro);
            Controls.Add(btnCancelar);
            Controls.Add(btnCadastrarCliente);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmCadastroCliente";
            Text = "Registrar Cliente";
            Load += CadastroCliente_Load;
            grpCadastro.ResumeLayout(false);
            grpCadastro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtNome;
        private Label lblNome;
        private Label lblCpf;
        private TextBox txtCpf;
        private Label lblTelefone;
        private TextBox txtTelefone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDataCadastro;
        private Button btnCancelar;
        private Button btnCadastrarCliente;
        private DateTimePicker dtCadastro;
        private GroupBox grpCadastro;
        private PictureBox picLogo;
    }
}