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


        private DadosSaidaVeiculo? dadosSaidaVeiculo = null;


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
            txtNumeroVaga.Text = _numVaga;
            txtNumeroVaga.Enabled = false;


                

        }


        private void btnRegistrarSaida_Click(object sender, EventArgs e)
        {


            if (dadosSaidaVeiculo == null)
            {
                MessageBox.Show("Não foi possível localizar o veículo");
                return;
            }



        }

        private void grpBuscarVeiculo_Enter(object sender, EventArgs e)
        {

        }

        private void btnBuscarPorPlaca_Click_1(object sender, EventArgs e)
        {
            dadosSaidaVeiculo = new DadosSaidaVeiculo();

            dadosSaidaVeiculo = SaidaRepository.BuscarMovimentacaoAbertaPorPlaca(mskPlacaveiculo.Text);

            if (dadosSaidaVeiculo == null)
            {
                MessageBox.Show("Veículo não encontrado", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                btnRegistrarSaida.Enabled = false;
                txtNomeCliente.Clear();
                txtCorModelo.Clear();

                return;
            }

            btnRegistrarSaida.Enabled = false;
            txtNomeCliente.Text = dadosSaidaVeiculo.NomeCliente;
            txtCorModelo.Text = $"{dadosSaidaVeiculo.Modelo}|{dadosSaidaVeiculo.Cor}";
        }

        private void txtNumeroVaga_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
