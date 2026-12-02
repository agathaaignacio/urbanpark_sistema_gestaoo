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
            txtCorModelo.Text = $"{dadosSaida.Cor}/{dadosSaida.Modelo}";
            txtNumeroVaga.Text = dadosSaida.NumeroVaga.ToString();
            dtInfDtHoraEntrada.Text = dadosSaida.DataHoraEntrada.ToString();

            atualizarHorarioSaida();

            DateTime dataHoraSaida = dtInfoDtSaida.Value
                .AddHours(dtInfoHrSaida.Value.Hour)
                .AddMinutes(dtInfoHrSaida.Value.Minute)
                .AddSeconds(dtInfoHrSaida.Value.Second);

            //MessageBox.Show(dataHoraSaida.ToString());

            calcularDiferencaPermanencia(dadosSaida.DataHoraEntrada, dataHoraSaida);

        }

        private void btnbtnAtualizarDtHora_Click(object sender, EventArgs e)
        {
            atualizarHorarioSaida();
        }


        private void atualizarHorarioSaida()
        {
            dtInfoDtSaida.Value = DateTime.Now.Date;
            dtInfoHrSaida.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);
        }

        private void calcularDiferencaPermanencia(DateTime hInicio, DateTime hFim)
        {
            TimeSpan diferenca = hFim - hInicio;

            int qtdHoras = (int)diferenca.TotalHours;

            int qtdTotalHoras = diferenca.Hours;
            int qtdMinutes = diferenca.Minutes;
            int qtdDias = diferenca.Days;

            if (qtdHoras >= 24)
            {
                txtInfoTempoPermanencia.Text = $"{qtdDias.ToString()} {(qtdDias > 1 ? "dias" : "dia")}, {qtdTotalHoras:D2}:{qtdMinutes:D2}";
            }
            else
            {
                txtInfoTempoPermanencia.Text = $"{qtdHoras:D2}:{qtdMinutes:D2}";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
