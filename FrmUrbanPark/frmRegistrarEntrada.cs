using backUrbanPark.Model;
using backUrbanPark.Repository;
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
    public partial class frmRegistrarEntrada : Form
    {
        private string _numVaga;
        private int _idVaga;

        private DadosEntradaVeiculo? dadosVeiculo = null;

        public frmRegistrarEntrada()
        {
            InitializeComponent();
        }

        public frmRegistrarEntrada(string numVaga, int idVaga) : this()
        {
            _numVaga = numVaga;
            _idVaga = idVaga;
        }

        private void frmRegistrarEntrada_Load(object sender, EventArgs e)
        {
            txtVagaSelecionada.Text = _numVaga;
            txtVagaSelecionada.Enabled = false;

            dtInfoDtEntrada.Value = DateTime.Now.Date;
            dtInfHrEntrada.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);

            dtInfHrEntrada.Enabled = false;
            dtInfoDtEntrada.Enabled = false;
        }

        private void btnBuscarPorPlaca_Click(object sender, EventArgs e)
        {
            dadosVeiculo = new DadosEntradaVeiculo();

            dadosVeiculo = EntradaRepository.BuscarDadosPorPlaca(mskPlacaveiculo.Text);

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Veículo não encontrado", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                btnRegistrarEntrada.Enabled = false;
                txtNomeCliente.Clear();
                txtCorModelo.Clear();

                return;
            }

            btnRegistrarEntrada.Enabled = true;
            txtNomeCliente.Text = dadosVeiculo.NomeCliente;
            txtCorModelo.Text = $"{dadosVeiculo.Modelo}|{dadosVeiculo.Cor}";
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            /* Criar um objeto de movimentação:
            - Data/Hora - OK
            - id_vaga - OK
            - id_veiculo - OK
            - id_funcionario - OK
            */

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Não foi possível encontrar o veículo");
                return;
            }


            DateTime dataHoraEntrada = dtInfoDtEntrada.Value.Date
                .AddHours(dtInfHrEntrada.Value.Hour).AddMinutes(dtInfHrEntrada.Value.Minute)
                .AddSeconds(dtInfHrEntrada.Value.Second);

            MessageBox.Show(dtInfHrEntrada.Value.ToString());


            int idVaga = this._idVaga;
            int idVeiculo = dadosVeiculo.IdVeiculo;
            int idFuncionario = 4;


            Movimentacao novaMovimentacao = new Movimentacao(idVeiculo, idVaga, idFuncionario, dataHoraEntrada);

            if (MovimentacaoRepository.RegistrarEntrada(novaMovimentacao))
            {
                MessageBox.Show("Movimentação Registrada com Sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
