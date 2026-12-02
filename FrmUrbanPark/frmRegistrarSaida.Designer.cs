namespace FrmUrbanPark
{
    partial class frmRegistrarSaida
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrarSaida));
            pnlCabecalho = new Panel();
            pictureBox1 = new PictureBox();
            grpBuscarVeiculo = new GroupBox();
            btnBuscarPorPlaca = new Button();
            mskPlacaveiculo = new MaskedTextBox();
            lblPlacaVeiculo = new Label();
            grpDadosVeiculo = new GroupBox();
            txtNumeroVaga = new TextBox();
            txtNomeCliente = new TextBox();
            lblVaga = new Label();
            txtCorModelo = new TextBox();
            lblCorModelo = new Label();
            lblCliente = new Label();
            grpMovimentacao = new GroupBox();
            btnAtualizarDtHora = new Button();
            dtInfDtHoraEntrada = new DateTimePicker();
            dtInfoHrSaida = new DateTimePicker();
            lblHoraSaida = new Label();
            dtInfoDtSaida = new DateTimePicker();
            lblDataSaida = new Label();
            lblDataHoraEntrada = new Label();
            grpCalculo = new GroupBox();
            pnlValorPagar = new Panel();
            lblValorAPagar = new Label();
            lblValorTotal = new Label();
            txtInfoTarifa = new TextBox();
            txtInfoTempoPermanencia = new TextBox();
            lblTempoPermanencia = new Label();
            lblTarifaVigente = new Label();
            btnRegistrarSaida = new Button();
            btnCancelar = new Button();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpBuscarVeiculo.SuspendLayout();
            grpDadosVeiculo.SuspendLayout();
            grpMovimentacao.SuspendLayout();
            grpCalculo.SuspendLayout();
            pnlValorPagar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.Controls.Add(pictureBox1);
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(837, 127);
            pnlCabecalho.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(837, 127);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // grpBuscarVeiculo
            // 
            grpBuscarVeiculo.Controls.Add(btnBuscarPorPlaca);
            grpBuscarVeiculo.Controls.Add(mskPlacaveiculo);
            grpBuscarVeiculo.Controls.Add(lblPlacaVeiculo);
            grpBuscarVeiculo.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            grpBuscarVeiculo.ForeColor = Color.DeepPink;
            grpBuscarVeiculo.Location = new Point(20, 146);
            grpBuscarVeiculo.Name = "grpBuscarVeiculo";
            grpBuscarVeiculo.Size = new Size(776, 75);
            grpBuscarVeiculo.TabIndex = 1;
            grpBuscarVeiculo.TabStop = false;
            grpBuscarVeiculo.Text = "Buscar Veículo";
            // 
            // btnBuscarPorPlaca
            // 
            btnBuscarPorPlaca.Font = new Font("Tahoma", 9.75F, FontStyle.Bold);
            btnBuscarPorPlaca.Image = (Image)resources.GetObject("btnBuscarPorPlaca.Image");
            btnBuscarPorPlaca.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscarPorPlaca.Location = new Point(384, 26);
            btnBuscarPorPlaca.Name = "btnBuscarPorPlaca";
            btnBuscarPorPlaca.Size = new Size(151, 29);
            btnBuscarPorPlaca.TabIndex = 2;
            btnBuscarPorPlaca.Text = "Buscar por Placa";
            btnBuscarPorPlaca.TextAlign = ContentAlignment.MiddleRight;
            btnBuscarPorPlaca.UseVisualStyleBackColor = true;
            // 
            // mskPlacaveiculo
            // 
            mskPlacaveiculo.Location = new Point(123, 30);
            mskPlacaveiculo.Name = "mskPlacaveiculo";
            mskPlacaveiculo.Size = new Size(132, 27);
            mskPlacaveiculo.TabIndex = 1;
            // 
            // lblPlacaVeiculo
            // 
            lblPlacaVeiculo.AutoSize = true;
            lblPlacaVeiculo.Font = new Font("Segoe UI", 9.75F);
            lblPlacaVeiculo.ForeColor = Color.Black;
            lblPlacaVeiculo.Location = new Point(6, 36);
            lblPlacaVeiculo.Name = "lblPlacaVeiculo";
            lblPlacaVeiculo.Size = new Size(106, 17);
            lblPlacaVeiculo.TabIndex = 0;
            lblPlacaVeiculo.Text = "Placa do Veículo:";
            // 
            // grpDadosVeiculo
            // 
            grpDadosVeiculo.Controls.Add(txtNumeroVaga);
            grpDadosVeiculo.Controls.Add(txtNomeCliente);
            grpDadosVeiculo.Controls.Add(lblVaga);
            grpDadosVeiculo.Controls.Add(txtCorModelo);
            grpDadosVeiculo.Controls.Add(lblCorModelo);
            grpDadosVeiculo.Controls.Add(lblCliente);
            grpDadosVeiculo.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            grpDadosVeiculo.ForeColor = Color.DeepPink;
            grpDadosVeiculo.Location = new Point(20, 227);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Size = new Size(363, 176);
            grpDadosVeiculo.TabIndex = 2;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados do Veículo";
            // 
            // txtNumeroVaga
            // 
            txtNumeroVaga.Location = new Point(62, 121);
            txtNumeroVaga.Name = "txtNumeroVaga";
            txtNumeroVaga.Size = new Size(124, 27);
            txtNumeroVaga.TabIndex = 9;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Location = new Point(62, 27);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(281, 27);
            txtNomeCliente.TabIndex = 5;
            // 
            // lblVaga
            // 
            lblVaga.AutoSize = true;
            lblVaga.Font = new Font("Segoe UI", 9.75F);
            lblVaga.ForeColor = Color.Black;
            lblVaga.Location = new Point(10, 124);
            lblVaga.Name = "lblVaga";
            lblVaga.Size = new Size(40, 17);
            lblVaga.TabIndex = 3;
            lblVaga.Text = "Vaga:";
            // 
            // txtCorModelo
            // 
            txtCorModelo.Location = new Point(106, 76);
            txtCorModelo.Name = "txtCorModelo";
            txtCorModelo.Size = new Size(170, 27);
            txtCorModelo.TabIndex = 4;
            // 
            // lblCorModelo
            // 
            lblCorModelo.AutoSize = true;
            lblCorModelo.Font = new Font("Segoe UI", 9.75F);
            lblCorModelo.ForeColor = Color.Black;
            lblCorModelo.Location = new Point(9, 81);
            lblCorModelo.Name = "lblCorModelo";
            lblCorModelo.Size = new Size(91, 17);
            lblCorModelo.TabIndex = 3;
            lblCorModelo.Text = "Cor / Modelo:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9.75F);
            lblCliente.ForeColor = Color.Black;
            lblCliente.Location = new Point(6, 32);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(50, 17);
            lblCliente.TabIndex = 3;
            lblCliente.Text = "Cliente:";
            // 
            // grpMovimentacao
            // 
            grpMovimentacao.Controls.Add(btnAtualizarDtHora);
            grpMovimentacao.Controls.Add(dtInfDtHoraEntrada);
            grpMovimentacao.Controls.Add(dtInfoHrSaida);
            grpMovimentacao.Controls.Add(lblHoraSaida);
            grpMovimentacao.Controls.Add(dtInfoDtSaida);
            grpMovimentacao.Controls.Add(lblDataSaida);
            grpMovimentacao.Controls.Add(lblDataHoraEntrada);
            grpMovimentacao.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            grpMovimentacao.ForeColor = Color.DeepPink;
            grpMovimentacao.Location = new Point(12, 409);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Size = new Size(371, 140);
            grpMovimentacao.TabIndex = 3;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // btnAtualizarDtHora
            // 
            btnAtualizarDtHora.BackColor = Color.Pink;
            btnAtualizarDtHora.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAtualizarDtHora.Location = new Point(268, 102);
            btnAtualizarDtHora.Name = "btnAtualizarDtHora";
            btnAtualizarDtHora.Size = new Size(97, 24);
            btnAtualizarDtHora.TabIndex = 6;
            btnAtualizarDtHora.Text = "Atualizar";
            btnAtualizarDtHora.UseVisualStyleBackColor = false;
            // 
            // dtInfDtHoraEntrada
            // 
            dtInfDtHoraEntrada.CustomFormat = "dd/MM/yyyy HH:mm";
            dtInfDtHoraEntrada.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            dtInfDtHoraEntrada.Format = DateTimePickerFormat.Custom;
            dtInfDtHoraEntrada.Location = new Point(164, 22);
            dtInfDtHoraEntrada.Name = "dtInfDtHoraEntrada";
            dtInfDtHoraEntrada.Size = new Size(201, 25);
            dtInfDtHoraEntrada.TabIndex = 5;
            dtInfDtHoraEntrada.Value = new DateTime(2026, 11, 26, 18, 10, 28, 0);
            // 
            // dtInfoHrSaida
            // 
            dtInfoHrSaida.CustomFormat = "HH:mm";
            dtInfoHrSaida.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            dtInfoHrSaida.Format = DateTimePickerFormat.Custom;
            dtInfoHrSaida.Location = new Point(114, 103);
            dtInfoHrSaida.Name = "dtInfoHrSaida";
            dtInfoHrSaida.Size = new Size(72, 25);
            dtInfoHrSaida.TabIndex = 4;
            // 
            // lblHoraSaida
            // 
            lblHoraSaida.AutoSize = true;
            lblHoraSaida.Font = new Font("Segoe UI", 9.75F);
            lblHoraSaida.ForeColor = Color.Black;
            lblHoraSaida.Location = new Point(13, 109);
            lblHoraSaida.Name = "lblHoraSaida";
            lblHoraSaida.Size = new Size(95, 17);
            lblHoraSaida.TabIndex = 4;
            lblHoraSaida.Text = "Hora de Saída:";
            // 
            // dtInfoDtSaida
            // 
            dtInfoDtSaida.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            dtInfoDtSaida.Format = DateTimePickerFormat.Short;
            dtInfoDtSaida.Location = new Point(105, 63);
            dtInfoDtSaida.Name = "dtInfoDtSaida";
            dtInfoDtSaida.Size = new Size(120, 25);
            dtInfoDtSaida.TabIndex = 4;
            dtInfoDtSaida.Value = new DateTime(2026, 11, 26, 18, 10, 28, 0);
            // 
            // lblDataSaida
            // 
            lblDataSaida.AutoSize = true;
            lblDataSaida.Font = new Font("Segoe UI", 9.75F);
            lblDataSaida.ForeColor = Color.Black;
            lblDataSaida.Location = new Point(11, 69);
            lblDataSaida.Name = "lblDataSaida";
            lblDataSaida.Size = new Size(93, 17);
            lblDataSaida.TabIndex = 4;
            lblDataSaida.Text = "Data de Saída:";
            // 
            // lblDataHoraEntrada
            // 
            lblDataHoraEntrada.AutoSize = true;
            lblDataHoraEntrada.Font = new Font("Segoe UI", 9.75F);
            lblDataHoraEntrada.ForeColor = Color.Black;
            lblDataHoraEntrada.Location = new Point(10, 28);
            lblDataHoraEntrada.Name = "lblDataHoraEntrada";
            lblDataHoraEntrada.Size = new Size(148, 17);
            lblDataHoraEntrada.TabIndex = 4;
            lblDataHoraEntrada.Text = "Data / Hora de Entrada:";
            // 
            // grpCalculo
            // 
            grpCalculo.Controls.Add(pnlValorPagar);
            grpCalculo.Controls.Add(txtInfoTarifa);
            grpCalculo.Controls.Add(txtInfoTempoPermanencia);
            grpCalculo.Controls.Add(lblTempoPermanencia);
            grpCalculo.Controls.Add(lblTarifaVigente);
            grpCalculo.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            grpCalculo.ForeColor = Color.DeepPink;
            grpCalculo.Location = new Point(389, 237);
            grpCalculo.Name = "grpCalculo";
            grpCalculo.Size = new Size(436, 166);
            grpCalculo.TabIndex = 4;
            grpCalculo.TabStop = false;
            grpCalculo.Text = "Cálculo do Estacionamento";
            // 
            // pnlValorPagar
            // 
            pnlValorPagar.BackColor = Color.FromArgb(215, 240, 215);
            pnlValorPagar.BorderStyle = BorderStyle.FixedSingle;
            pnlValorPagar.Controls.Add(lblValorAPagar);
            pnlValorPagar.Controls.Add(lblValorTotal);
            pnlValorPagar.Location = new Point(21, 108);
            pnlValorPagar.Name = "pnlValorPagar";
            pnlValorPagar.Size = new Size(394, 42);
            pnlValorPagar.TabIndex = 8;
            // 
            // lblValorAPagar
            // 
            lblValorAPagar.BackColor = Color.Transparent;
            lblValorAPagar.Dock = DockStyle.Left;
            lblValorAPagar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorAPagar.ForeColor = Color.FromArgb(20, 30, 20);
            lblValorAPagar.Location = new Point(0, 0);
            lblValorAPagar.Name = "lblValorAPagar";
            lblValorAPagar.Padding = new Padding(10, 0, 0, 0);
            lblValorAPagar.Size = new Size(130, 40);
            lblValorAPagar.TabIndex = 5;
            lblValorAPagar.Text = "Valor a Pagar:";
            lblValorAPagar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblValorTotal
            // 
            lblValorTotal.BackColor = Color.Transparent;
            lblValorTotal.Dock = DockStyle.Right;
            lblValorTotal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorTotal.ForeColor = Color.FromArgb(10, 55, 15);
            lblValorTotal.Location = new Point(280, 0);
            lblValorTotal.Name = "lblValorTotal";
            lblValorTotal.Padding = new Padding(0, 0, 12, 0);
            lblValorTotal.Size = new Size(112, 40);
            lblValorTotal.TabIndex = 5;
            lblValorTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtInfoTarifa
            // 
            txtInfoTarifa.Location = new Point(104, 69);
            txtInfoTarifa.Name = "txtInfoTarifa";
            txtInfoTarifa.Size = new Size(141, 27);
            txtInfoTarifa.TabIndex = 8;
            // 
            // txtInfoTempoPermanencia
            // 
            txtInfoTempoPermanencia.Location = new Point(162, 25);
            txtInfoTempoPermanencia.Name = "txtInfoTempoPermanencia";
            txtInfoTempoPermanencia.Size = new Size(253, 27);
            txtInfoTempoPermanencia.TabIndex = 8;
            // 
            // lblTempoPermanencia
            // 
            lblTempoPermanencia.AutoSize = true;
            lblTempoPermanencia.Font = new Font("Segoe UI", 9.75F);
            lblTempoPermanencia.ForeColor = Color.Black;
            lblTempoPermanencia.Location = new Point(8, 29);
            lblTempoPermanencia.Name = "lblTempoPermanencia";
            lblTempoPermanencia.Size = new Size(148, 17);
            lblTempoPermanencia.TabIndex = 5;
            lblTempoPermanencia.Text = "Tempo de Permanência:";
            // 
            // lblTarifaVigente
            // 
            lblTarifaVigente.AutoSize = true;
            lblTarifaVigente.Font = new Font("Segoe UI", 9.75F);
            lblTarifaVigente.ForeColor = Color.Black;
            lblTarifaVigente.Location = new Point(8, 72);
            lblTarifaVigente.Name = "lblTarifaVigente";
            lblTarifaVigente.Size = new Size(91, 17);
            lblTarifaVigente.TabIndex = 5;
            lblTarifaVigente.Text = "Tarifa Vigente:";
            // 
            // btnRegistrarSaida
            // 
            btnRegistrarSaida.BackColor = Color.OliveDrab;
            btnRegistrarSaida.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnRegistrarSaida.ForeColor = Color.White;
            btnRegistrarSaida.Image = (Image)resources.GetObject("btnRegistrarSaida.Image");
            btnRegistrarSaida.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarSaida.Location = new Point(506, 539);
            btnRegistrarSaida.Name = "btnRegistrarSaida";
            btnRegistrarSaida.Size = new Size(144, 36);
            btnRegistrarSaida.TabIndex = 6;
            btnRegistrarSaida.Text = "Registrar Saída";
            btnRegistrarSaida.TextAlign = ContentAlignment.MiddleRight;
            btnRegistrarSaida.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Transparent;
            btnCancelar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(671, 539);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(105, 36);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // frmRegistrarSaida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(837, 596);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrarSaida);
            Controls.Add(grpCalculo);
            Controls.Add(grpMovimentacao);
            Controls.Add(grpDadosVeiculo);
            Controls.Add(grpBuscarVeiculo);
            Controls.Add(pnlCabecalho);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmRegistrarSaida";
            Text = "Registrar Saída";
            Load += frmRegistrarSaida_Load;
            Click += btnCancelar_Click;
            pnlCabecalho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpBuscarVeiculo.ResumeLayout(false);
            grpBuscarVeiculo.PerformLayout();
            grpDadosVeiculo.ResumeLayout(false);
            grpDadosVeiculo.PerformLayout();
            grpMovimentacao.ResumeLayout(false);
            grpMovimentacao.PerformLayout();
            grpCalculo.ResumeLayout(false);
            grpCalculo.PerformLayout();
            pnlValorPagar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private PictureBox pictureBox1;
        private GroupBox grpBuscarVeiculo;
        private Label lblPlacaVeiculo;
        private Button btnBuscarPorPlaca;
        private MaskedTextBox mskPlacaveiculo;
        private GroupBox grpDadosVeiculo;
        private Label lblCliente;
        private Label lblCorModelo;
        private TextBox txtCorModelo;
        private Label lblVaga;
        private GroupBox grpMovimentacao;
        private Label lblDataHoraEntrada;
        private DateTimePicker dtInfoHrSaida;
        private Label lblHoraSaida;
        private DateTimePicker dtInfoDtSaida;
        private Label lblDataSaida;
        private GroupBox grpCalculo;
        private Label lblTempoPermanencia;
        private Label lblValorAPagar;
        private Label lblTarifaVigente;
        private Label lblValorTotal;
        private Button btnRegistrarSaida;
        private TextBox txtNomeCliente;
        private TextBox txtNumeroVaga;
        private TextBox txtInfoTempoPermanencia;
        private TextBox txtInfoTarifa;
        private Panel pnlValorPagar;
        private Button btnCancelar;
        private DateTimePicker dtInfDtHoraEntrada;
        private Button btnAtualizarDtHora;
    }
}