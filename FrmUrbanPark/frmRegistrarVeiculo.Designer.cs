namespace FrmUrbanPark
{
    partial class frmRegistrarVeiculo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrarVeiculo));
            grpCadastroVeiculo = new GroupBox();
            txtNome = new TextBox();
            lblPlaca = new Label();
            lblModelo = new Label();
            txtCpf = new TextBox();
            lblCor = new Label();
            textBox3 = new TextBox();
            btnCancelar = new Button();
            btnCadastrarCliente = new Button();
            picLogo = new PictureBox();
            grpCadastroVeiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // grpCadastroVeiculo
            // 
            grpCadastroVeiculo.Controls.Add(lblCor);
            grpCadastroVeiculo.Controls.Add(textBox3);
            grpCadastroVeiculo.Controls.Add(txtNome);
            grpCadastroVeiculo.Controls.Add(lblPlaca);
            grpCadastroVeiculo.Controls.Add(lblModelo);
            grpCadastroVeiculo.Controls.Add(txtCpf);
            grpCadastroVeiculo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCadastroVeiculo.Location = new Point(12, 142);
            grpCadastroVeiculo.Name = "grpCadastroVeiculo";
            grpCadastroVeiculo.Size = new Size(656, 121);
            grpCadastroVeiculo.TabIndex = 23;
            grpCadastroVeiculo.TabStop = false;
            grpCadastroVeiculo.Text = "Cadastro de Cliente:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(63, 41);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(165, 23);
            txtNome.TabIndex = 4;
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlaca.Location = new Point(9, 41);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(47, 20);
            lblPlaca.TabIndex = 5;
            lblPlaca.Text = "Placa:";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            lblModelo.Location = new Point(259, 43);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(59, 20);
            lblModelo.TabIndex = 6;
            lblModelo.Text = "Modelo:";
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(324, 41);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(149, 23);
            txtCpf.TabIndex = 7;
            // 
            // lblCor
            // 
            lblCor.AutoSize = true;
            lblCor.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            lblCor.Location = new Point(500, 42);
            lblCor.Name = "lblCor";
            lblCor.Size = new Size(35, 20);
            lblCor.TabIndex = 17;
            lblCor.Text = "Cor:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(541, 42);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(109, 23);
            textBox3.TabIndex = 18;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(242, 242, 242);
            btnCancelar.Font = new Font("Segoe UI", 9.75F);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(530, 287);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(93, 34);
            btnCancelar.TabIndex = 25;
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
            btnCadastrarCliente.Location = new Point(410, 287);
            btnCadastrarCliente.Name = "btnCadastrarCliente";
            btnCadastrarCliente.Size = new Size(98, 34);
            btnCadastrarCliente.TabIndex = 24;
            btnCadastrarCliente.Text = "Cadastrar";
            btnCadastrarCliente.TextAlign = ContentAlignment.MiddleRight;
            btnCadastrarCliente.UseVisualStyleBackColor = false;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Dock = DockStyle.Top;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(0, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(705, 122);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 26;
            picLogo.TabStop = false;
            // 
            // frmRegistrarVeiculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 379);
            Controls.Add(picLogo);
            Controls.Add(btnCancelar);
            Controls.Add(btnCadastrarCliente);
            Controls.Add(grpCadastroVeiculo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmRegistrarVeiculo";
            Text = "Registrar Veículo";
            grpCadastroVeiculo.ResumeLayout(false);
            grpCadastroVeiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox grpCadastroVeiculo;
        private Label lblCor;
        private TextBox textBox3;
        private TextBox txtNome;
        private Label lblPlaca;
        private Label lblModelo;
        private TextBox txtCpf;
        private Button btnCancelar;
        private Button btnCadastrarCliente;
        private PictureBox picLogo;
    }
}