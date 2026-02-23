using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XGI_2025_2;

namespace Projeto_POO
{
    internal class ContratoAluguel
    {
        private Imovel _imovel;
        private DateTime _inicio;
        private DateTime _fim;
        /// <summary>
        /// Construtor da classe ContratoAluguel.
        /// </summary>
        /// <param name="imovel">Objeto da classe imóvel.</param>
        /// <param name="inicio">inicio do contrato MM/AA.</param>
        /// <param name="fim">término do contrato MM/AA.</param>
        public ContratoAluguel(Imovel imovel, DateTime inicio, DateTime fim)
        {
            _imovel = imovel;
            _inicio = inicio;
            _fim = fim;
        }
        /// <summary>
        /// Método para retornar a data de início do contrato.
        /// </summary>
        /// <returns>Data de início do contrato</returns>
        public DateTime DataInicio()
        {
            return _inicio;
        }
        /// <summary>
        /// Método que retorna a data de término do contrato.
        /// </summary>
        /// <returns>Data de término do contrato</returns>
       public DateTime DataFim()
        {
            return _fim;
        }
        /// <summary>
        /// Metodo que retorna o valor do Aluguel do Imovel.
        /// </summary>
        /// <returns>Valor do aluguel do imóvel.</returns>
        public double ValorAluguel()
        {
            return _imovel.ValorAluguel();
        }
       
        /// <summary>
        /// Método que retorna o total de despesas do imóvel no mês que ele estava alugado.
        /// </summary>
        /// <param name="mesref">Mês para verificar se estava em um contrato para gerar as despesas </param>
        /// <returns>Total de despesas do imóvel em um mês específico.</returns>
        public double TotalDespesas(string mesref)
        {
            string[] partes = mesref.Split('/');
            int mes = int.Parse(partes[0]);
            int ano = 2000 + int.Parse(partes[1]);

            DateTime data = new DateTime(ano, mes, 1);

            if (data >= _inicio && data <= _fim)
            {
                return _imovel.DespesaMes(mesref);
            }

            return 0;
        }
    }
}

