using BackUrbanPark.Model.DTO;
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
    public partial class frmCadastroCliente : Form
    {
        private string nomeCliente;
        private string cpfCliente;
        private string telefoneCliente;
        private string emailCliente;
        private DateTime dataCadastro_Cliente;

        private DadosCadastroCliente? dadosCliente = null;

        public frmCadastroCliente()
        {
            InitializeComponent();
        }

        public frmCadastroCliente(string nomeCliente, string cpfCliente, string telefoneCliente, string emailCliente, DateTime dataCadastro_Cliente, DadosCadastroCliente? dadosCliente)
        {
            this.nomeCliente = nomeCliente;
            this.cpfCliente = cpfCliente;
            this.telefoneCliente = telefoneCliente;
            this.emailCliente = emailCliente;
            this.dataCadastro_Cliente = dataCadastro_Cliente;
            this.dadosCliente = dadosCliente;
        }

        private void CadastroCliente_Load(object sender, EventArgs e)
        {
            txtNome.Text = nomeCliente;
            txtNome.Text = nomeCliente;
            txtNome.Text = nomeCliente;
            txtNome.Text = nomeCliente;

            txtNome.Enabled = false;

            dtCadastro.Value = DateTime.Now.Date;
            dtCadastro.Enabled = false;
        }



        private void btnCadastrarCliente_Click(object sender, EventArgs e)
        {
            if (dadosCliente == null)
            {
                MessageBox.Show("Não foi possível encontrar o veículo");
                return;
            }
        }
    }
}
