using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BackUrbanPark.Model.DTO
{
    internal class DadosCadastroCliente
    {
        private string nomeCliente;
        private string cpfCliente;
        private string telefoneCliente;
        private string emailCliente;
        private DateTime dataCadastro_Cliente;
    

        public string NomeCliente { get => nomeCliente; set => nomeCliente = value; }
        public string CpfCliente { get => cpfCliente; set => cpfCliente = value; }
        public string TelefoneCliente { get => telefoneCliente; set => telefoneCliente = value; }
        public string EmailCliente { get => emailCliente; set => emailCliente = value; }
        public DateTime DataCadastro_Cliente { get => dataCadastro_Cliente; set => dataCadastro_Cliente = value; }
    }
  }

