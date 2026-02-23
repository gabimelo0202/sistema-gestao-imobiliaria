using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_POO
{

    public class ContaAgua : IDespesa
    {
        private static readonly double[] Tarifas = { 3.65, 9.10, 11.95, 14.85 };
        private static readonly double[] Faixas = { 10, 20, 40, double.MaxValue };
        private const double TaxaEsgoto = 0.75;      
        private const double ICMS = 22.0 / 100.0;    
        private string _mesReferencia;
        private int _leituraAtual;
        private int _leituraAnterior;

        public ContaAgua(string mesRef, int leituraAtual, int leituraAnterior)
        {
            if (string.IsNullOrWhiteSpace(mesRef))
                throw new ArgumentException("O mês de referência não pode ser vazio.");

            if (leituraAnterior < 0)
                throw new ArgumentException("A leitura anterior não pode ser negativa.");

            if (leituraAtual < 0)
                throw new ArgumentException("A leitura atual não pode ser negativa.");

            if (leituraAtual <= leituraAnterior)
                throw new ArgumentException("A leitura atual deve ser maior que a leitura anterior.");

            _mesReferencia = mesRef;
            _leituraAnterior = leituraAnterior;
            _leituraAtual = leituraAtual;
        }

        public int Consumo()
        {
            int consumo = _leituraAtual - _leituraAnterior;

            if (consumo <= 0)
                throw new InvalidOperationException("O consumo calculado é inválido.");

            return consumo;
        }

        private double ValorAgua()
        {
            int consumo = Consumo();
            double total = 0;
            int restante = consumo;
            int limiteAnterior = 0;

            for (int i = 0; i < Faixas.Length; i++)
            {
                if (restante <= 0) break;

                int limiteFaixa = (int)Faixas[i];

                int capacidadeFaixa =
                    i == 0 ? limiteFaixa : (limiteFaixa - limiteAnterior);

                int consumoNaFaixa = Math.Min(restante, capacidadeFaixa);

                if (consumoNaFaixa < 0)
                    throw new InvalidOperationException("Erro ao calcular consumo por faixa.");

                total += consumoNaFaixa * Tarifas[i];

                restante -= consumoNaFaixa;
                limiteAnterior = limiteFaixa;
            }

            return total;
        }

        private double ValorEsgoto()
        {
            double agua = ValorAgua();
            if (agua < 0)
                throw new InvalidOperationException("Valor da água não pode ser negativo.");

            return agua * TaxaEsgoto;
        }

        private double ValorICMS(double valorBase)
        {
            if (valorBase < 0)
                throw new ArgumentException("O valor base do ICMS não pode ser negativo.");

            return valorBase * ICMS;
        }

        public double ValorConta()
        {
            double agua = ValorAgua();
            double esgoto = ValorEsgoto();

            double subtotal = agua + esgoto;

            if (subtotal < 0)
                throw new InvalidOperationException("Subtotal da conta é inválido.");

            double icms = ValorICMS(subtotal);

            return Math.Round(subtotal + icms, 2);
        }

        public IDespesa MaisCara(IDespesa outra)
        {
            if (outra == null)
                throw new ArgumentNullException(nameof(outra), "A despesa comparada não pode ser nula.");

            return this.ValorConta() >= outra.ValorConta() ? this : outra;
        }

        public string Resumo()
        {
            return $"Conta Água - {_mesReferencia} | Consumo: {Consumo()} m³ | Valor: {ValorConta():C2}";
        }
    }

}
