using BackUrbanPark.Model.DTO;
using BackUrbanPark.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrmUrbanPark
{
    public partial class frmRegistrarSaida : Form
    {
        private string _numVaga;
        private int _idVaga;

        public frmRegistrarSaida()
        {
            InitializeComponent();
        }

        public frmRegistrarSaida(string numVaga, int idVaga) : this()
        {
            _numVaga = numVaga;
            _idVaga = idVaga;

        }

        private void frmRegistrarSaida_Load(object sender, EventArgs e)
        {
            DadosSaidaVeiculo? dadosSaida = SaidaRepository.BuscarMovimentacaoAbertaPorIdVaga(_idVaga);

            if (dadosSaida == null)
            {
                MessageBox.Show("Movimentação não encontrada", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            mskPlacaveiculo.Text = dadosSaida.Placa;
            txtNomeCliente.Text = dadosSaida.NomeCliente;
            txtCorModelo.Text = $"{dadosSaida.Modelo}|{dadosSaida.Cor}";
            txtNumeroVaga.Text = dadosSaida.NumeroVaga.ToString();
            dtInfDtHoraEntrada.Text = dadosSaida.DataHoraEntrada.ToString();

            dtInfoDtSaida.Value = DateTime.Now.Date;
            dtInfoHrSaida.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);
        }

        private void txtNumeroVaga_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
