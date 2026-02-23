using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace XGI_2025_2 {
    public class Proprietario {
        private double _pctAluguel = 0.87;
        private string _nome;
        private string _documento;
        private LinkedList<Imovel> _imoveis;
        /// <summary>
        /// Construtor da classe Proprietário.
        /// </summary>
        /// <param name="nome">Nome do proprietário</param>
        /// <param name="doc">Documento referente ao proprietário</param>
        public Proprietario(string nome, string doc) {
            _nome = nome;
            _documento = doc;
            _imoveis = new LinkedList<Imovel>();
        }
        /// <summary>
        /// Método que Adiciona imóveis ao proprietário.
        /// </summary>
        /// <param name="imovel">imóvel a ser incluído</param>
        /// <returns>Retorna a quantidade de imóveis incluídos</returns>
        
        public int IncluirImovel(Imovel imovel) {
            _imoveis.AddLast(imovel);
            return _imoveis.Count();
        }
        /// <summary>
        /// Pegar o nome do proprietário.
        /// </summary>
        /// <returns>Nome do proprietário.</returns>
        public string Getnome()
        {
            return _nome;
        }
        /// <summary>
        /// Método que exibe um relatório de todos os imóveis cadastrados ao proprietário.
        /// </summary>
        /// <returns>lista dos imóveis e suas informações</returns>
        public string RelatorioImoveis() {
            StringBuilder sb = new StringBuilder("Imóveis de " + _nome + "(" + _documento + "):");
            foreach(Imovel imovel in _imoveis) {
                sb.Append("\n" + imovel.ResumoAnual());
            }
            return sb.ToString();
        }
        /// <summary>
        /// Método para calcular a despesa de cada imóvel no mês informado.
        /// </summary>
        /// <param name="mesRef">Mês informado para o cálculo da despesa</param>
        /// <returns>Retorna o valor total das despesas no mês</returns>
        public double DespesaMes(string mesRef) {
            double valor = 0d;
            foreach(Imovel imovel in _imoveis) {
                valor += imovel.DespesaMes(mesRef);
            }
            return valor;
        }

        /// <summary>
        /// Método de impressão.
        /// </summary>
        /// <returns>Retorna os dados do proprietário</returns>
        public override string ToString() {
            return $"{_nome} ({_documento}), possuindo um total de {_imoveis.Count} imóveis.";
        }

        /// <summary>
        /// Método para pegar o código hash do documento.
        /// </summary>
        /// <returns>Código do documento</returns>
        public override int GetHashCode() {
            return _documento.GetHashCode();
        }

        /// <summary>
        /// Método Equals para comparar dois proprietários e verificar se eles possuem o mesmo documento.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj) {
            Proprietario outro = (Proprietario)obj;
            return _documento == outro._documento;
        }
        /// <summary>
        /// Método que vai devolver o lucro ou gastos do proprietário no mês específico
        /// </summary>
        /// <param name="mesref">mês de referência a ser verificado</param>
        /// <returns>lucro ou prejuízo do proprietário</returns>
        public double ResultadoEm(string mesref)
        {
            double total = 0;

            foreach (Imovel imovel in _imoveis)
            {
                
                if (!imovel.EstaLivreEm(mesref))
                {
                    total += imovel.ValorAluguel() * _pctAluguel;
                }
                else
                {
                    
                    total -= imovel.DespesaMes(mesref);
                }
            }

            return total;
        }

        /// <summary>
        /// Método que calcula o total de despesas de um imóvel somando a partir do mês de início até o mês atual.
        /// </summary>
        /// <param name="mesinicio">Primeiro mês de despesas.</param>
        /// <returns>valor total das despesas de um período.</returns>
        public double ResultadoDesde(string mesinicio)
        {
            string[] partes = mesinicio.Split('/');
            int mes = int.Parse(partes[0]);
            int ano = 2000 + int.Parse(partes[1]);

            DateTime atual = new DateTime(ano, mes, 1);
            DateTime fim = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            double total = 0;

            while (atual <= fim)
            {
                string mesref = atual.Month + "/" + (atual.Year - 2000);
                total += ResultadoEm(mesref);

                atual = new DateTime(atual.Year, atual.Month, 1).AddMonths(1);
            }

            return total;
        }

    }

}
