using Microsoft.Win32;
using Projeto_POO;
using System.Drawing;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace XGI_2025_2
{
    public abstract class Imovel
	{
        private const int QuantContas = 24;
        private const double AliquotaIPTU = 0.8 / 100;
        private int _registro;
        private double _valorVenda;
        private double _aliquotaAluguel;
        private HashSet<EBeneficio> _beneficios;
        protected LinkedList<IDespesa> _contas;
        private Dictionary<string, ContratoAluguel> _contratos;

        /// <summary>
        /// Construtor da classe Imovel.
        /// </summary>
        /// <param name="registro">registro do imóvel.</param>
        /// <param name="valor">valor de compra do imóvel</param>
        /// <param name="pctAluguel">aliquota de aluguel do imóvel</param>
        /// <exception cref="ArgumentException">Lança exceção se o registro, valor ou alíquota de aluguel forem menores ou iguais a zero.</exception>
        protected Imovel(int registro, double valor, double pctAluguel)
        {
            if (registro <= 0)
            {
                throw new ArgumentException("O registro do imóvel deve ser um número maior que zero.");
            }
            if (valor <= 0)
            {
                throw new ArgumentException("O valor do imóvel deve ser um número maior que zero.");
            }
            if (pctAluguel <= 0)
            {
                throw new ArgumentException("A alíquota de aluguel deve ser um número maior que zero.");
            }
            _registro = registro;
            _valorVenda = valor;
            _aliquotaAluguel = pctAluguel;
            _beneficios = new HashSet<EBeneficio>();
            _contas = new LinkedList<IDespesa>();
            _contratos = new Dictionary<string, ContratoAluguel>();
        }


        /// <summary>
		/// Calcula o valor do IPTU
		/// </summary>
		/// <returns>Retorna o valor do IPTU</returns>
        protected double ValorIPTU()
        {
            return _valorVenda * AliquotaIPTU;
        }

        /// <summary>
        /// Calcula o valor total dos benefícios adicionais.
        /// </summary>
        /// <returns>Um double do valor total de todos os benefícios do imóvel.</returns>
        protected double ValorBeneficios()
        {
            double total = 0.0;
            foreach (EBeneficio beneficio in _beneficios)
            {
                total += beneficio.ValorAdicional();
            }
            return total;
        }

        /// <summary>
        /// Calcula o valor do aluguel mensal do imóvel.
        /// </summary>
        /// <returns>Retorna o valor bruto do aluguel.</returns>
        public double ValorAluguel()
        {
            return _valorVenda * _aliquotaAluguel + ValorBeneficios();
        }

        /// <summary>
        /// Registra uma nova conta no imóvel. 
		/// Mantém no máximo 24 contas, removendo a mais antiga se necessário.
        /// </summary>
        /// <param name="conta">Conta de energia a ser registrada</param>
        /// <returns>Retorna a quantidade de contas registradas.</returns>
        public int RegistrarConta(IDespesa conta)
        {
            if (_contas.Count == QuantContas)
                _contas.RemoveFirst();
            _contas.AddLast(conta);
            return _contas.Count;
        }

        /// <summary>
        /// Calcula o valor médio das contas registradas.
        /// </summary>
        /// <returns>Retorna a média do valor das contas.</returns>
        public double ValorMedioContas()
        {
            double valor = 0d;
            foreach (IDespesa conta in _contas)
                valor += conta.ValorConta();
            return valor / _contas.Count;
        }

        /// <summary>
        /// Adiciona um beneficio ao HashSet de beneficios
        /// </summary>
        /// <param name="beneficio">enum de beneficio do imóvel</param>
        /// <returns>true se o benefício foi adicionado (não existia antes) e false
		/// se o imóvel já possuía esse benefício.</returns>
        /// <exception cref="ArgumentNullException">lançada caso o benefício ser null</exception>
        public bool IncluirBeneficio(EBeneficio beneficio)
        {
            if (beneficio == null)
                throw new ArgumentNullException();
            return _beneficios.Add(beneficio);
        }

        /// <summary>
        /// Busca o valor da conta mais cara registrada.
        /// </summary>
        /// <returns>Retorna o valor da conta mais alta. Se não tiver contas, retorna null.</returns>
        public IDespesa ContaMaisCara()
        {
            IDespesa maisCara = null;
            if (_contas.Count > 0)
            {
                maisCara = _contas.First();
                foreach (IDespesa d in _contas)
                {
                    if (d.MaisCara(maisCara) == d)
                        maisCara = d;
                }

            }
            return maisCara;
        }

        /// <summary>
        /// Lista todas as contas com o valor acima da média.
        /// </summary>
        /// <returns>
        /// Retorna uma string com os resumos das contas acima da média.
        /// </returns
        public string ContasAcimaDaMedia()
        {
            double media = ValorMedioContas();
            StringBuilder acimaMedia = new StringBuilder($"Contas com valor acima da média de {media:C2}.");

            foreach (IDespesa conta in _contas)
            {
                if (conta.ValorConta() > media)
                    acimaMedia.Append($"\n{conta.ToString()}");
            }
            return acimaMedia.ToString();
        }

        /// <summary>
        /// Determina se o imóvel está livre para aluguel no mês especificado.
        /// </summary>
        /// <remarks>O método verifica se o imóvel já foi alugado. Se não, é considerado disponível. Se já foi,
        /// ele determina se está livre comparando o mês desejado com o mês seguinte 
        /// ao término do último contrato de aluguel.</remarks>
        /// <param name="mesRef">string do mês de referência desejado no formato "MM/yyyy".</param>
        /// <returns>bool que determina se está disponível ou não</returns>
        public bool EstaLivreEm(string mesRef)
        {
            if (_contratos.Count == 0)
            {
                return true; 
            }

            DateTime fimDoUltimoContrato = _contratos.Values.Max(c => c.DataFim());

            DateTime mesDesejado = DateTime.ParseExact(mesRef, "MM/yyyy", null);
            DateTime primeiroDiaDoMesDesejado = new DateTime(mesDesejado.Year, mesDesejado.Month, 1);

            DateTime proximoMesLivre = new DateTime(fimDoUltimoContrato.Year, fimDoUltimoContrato.Month, 1).AddMonths(1);

            return primeiroDiaDoMesDesejado >= proximoMesLivre;
        }

        /// <summary>
        /// Registra um novo contrato de aluguel para o imóvel.
        /// </summary>
        /// <param name="novo">Recebe um objeto ContratoAluguel que representa um novo contrato.</param>
        /// <returns>O número total de contratos.</returns>
        /// <exception cref="ArgumentNullException">Lança excessão se o novo contrato é null.</exception>
        /// <exception cref="ArgumentException">Lançada se o prazo do contrato é menor que 3 meses.</exception>
        /// <exception cref="ArgumentException">Lançada se a data de começo do novo contrato é mais cedo do que é permitido.</exception>
        public int RegistrarContrato(ContratoAluguel novo)
        {
            if (novo == null)
                throw new ArgumentNullException(nameof(novo));

            int meses = ((novo.DataFim().Year - novo.DataInicio().Year) * 12) + novo.DataFim().Month - novo.DataInicio().Month + 1;
            if (meses < 3)
                throw new ArgumentException("O contrato deve ter no mínimo 3 meses.");

            if (_contratos.Count > 0)
            {
                DateTime ultimoFim = _contratos.Values.Max(c => c.DataFim());

                DateTime primeiroDiaPermitido = new DateTime(ultimoFim.Year, ultimoFim.Month, 1).AddMonths(1);

                if (novo.Inicio < primeiroDiaPermitido)
                    throw new ArgumentException($"Imóvel só pode ser alugado novamente a partir de {primeiroDiaPermitido:MM/yyyy}");
            }

            string chave = novo.DataInicio().ToString("MM/yyyy");
            _contratos.Add(chave, novo);

            return _contratos.Count;
        }


        /// <summary>
        /// Gera um resumo anual do imóvel com todas as contas registradas, valor do IPTU e aluguel bruto.
        /// </summary>
        /// <returns>
        /// Retorna uma string com o resumo de todas as contas registradas.
        /// </returns> 
        public string ResumoAnual()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"RESUMO ANUAL - Imóvel {_registro}");
            sb.AppendLine($"Valor do IPTU: {ValorIPTU():C2}");
            sb.AppendLine($"Valor do aluguel bruto: {ValorAluguel():C2}");
            sb.AppendLine($"\nÚltimas {_contas.Count} despesas:");

            foreach (IDespesa d in _contas)
                sb.AppendLine($"\n{d.ToString()}");

            return sb.ToString();
        }

        /// <summary>
        /// Recebe o mês de referência e retorna o total de despesas do imóvel nesse mês
        /// </summary>
        /// <param name="mesRef">mês de referencia</param>
        /// <returns>Total de despesas do imovel no mês especificado</returns>
        public abstract double DespesasMes(String mesRef);

        public override int GetHashCode()
        {
            return _registro;
        }

        public override bool Equals(Object obj)
        {
            Imovel outro = obj as Imovel;
            return outro._registro == this._registro;
        }


        public override string ToString()
        {
            return $"Imóvel {_registro} ({_valorVenda:C2}), com {_beneficios.Count} benefícios";
        }
    }
}
