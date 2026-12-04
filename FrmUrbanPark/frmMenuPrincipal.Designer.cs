namespace FrmUrbanPark
{
    partial class frmMenuPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenuPrincipal));
            picLogo = new PictureBox();
            btnCadastro = new Button();
            btnCadastrarVeiculo = new Button();
            btnVagas = new Button();
            btnSair = new Button();
            lblOpcao = new Label();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Dock = DockStyle.Top;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(0, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(698, 121);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 18;
            picLogo.TabStop = false;
            // 
            // btnCadastro
            // 
            btnCadastro.BackColor = Color.FromArgb(205, 96, 144);
            btnCadastro.FlatStyle = FlatStyle.Popup;
            btnCadastro.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCadastro.ForeColor = Color.White;
            btnCadastro.Location = new Point(266, 214);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(187, 67);
            btnCadastro.TabIndex = 19;
            btnCadastro.Text = "Cadastrar Cliente";
            btnCadastro.UseVisualStyleBackColor = false;
            // 
            // btnCadastrarVeiculo
            // 
            btnCadastrarVeiculo.BackColor = Color.FromArgb(205, 96, 144);
            btnCadastrarVeiculo.FlatStyle = FlatStyle.Popup;
            btnCadastrarVeiculo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrarVeiculo.ForeColor = Color.White;
            btnCadastrarVeiculo.Location = new Point(266, 301);
            btnCadastrarVeiculo.Name = "btnCadastrarVeiculo";
            btnCadastrarVeiculo.Size = new Size(187, 67);
            btnCadastrarVeiculo.TabIndex = 20;
            btnCadastrarVeiculo.Text = "Cadastrar Veículo";
            btnCadastrarVeiculo.UseVisualStyleBackColor = false;
            // 
            // btnVagas
            // 
            btnVagas.BackColor = Color.FromArgb(205, 96, 144);
            btnVagas.FlatStyle = FlatStyle.Popup;
            btnVagas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnVagas.ForeColor = Color.White;
            btnVagas.Location = new Point(266, 385);
            btnVagas.Name = "btnVagas";
            btnVagas.Size = new Size(187, 67);
            btnVagas.TabIndex = 21;
            btnVagas.Text = "Vagas";
            btnVagas.UseVisualStyleBackColor = false;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(242, 242, 242);
            btnSair.Font = new Font("Segoe UI", 9.75F);
            btnSair.Image = (Image)resources.GetObject("btnSair.Image");
            btnSair.ImageAlign = ContentAlignment.MiddleLeft;
            btnSair.Location = new Point(626, 451);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(67, 34);
            btnSair.TabIndex = 22;
            btnSair.Text = "Sair";
            btnSair.TextAlign = ContentAlignment.MiddleRight;
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // lblOpcao
            // 
            lblOpcao.AutoSize = true;
            lblOpcao.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOpcao.Location = new Point(232, 156);
            lblOpcao.Name = "lblOpcao";
            lblOpcao.Size = new Size(252, 37);
            lblOpcao.TabIndex = 23;
            lblOpcao.Text = "Escolha uma opção";
            // 
            // frmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(698, 495);
            Controls.Add(lblOpcao);
            Controls.Add(btnSair);
            Controls.Add(btnVagas);
            Controls.Add(btnCadastrarVeiculo);
            Controls.Add(btnCadastro);
            Controls.Add(picLogo);
            Name = "frmMenuPrincipal";
            Text = "frmMenuPrincipal";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picLogo;
        private Button btnCadastro;
        private Button btnCadastrarVeiculo;
        private Button btnVagas;
        private Button btnSair;
        private Label lblOpcao;
    }
}