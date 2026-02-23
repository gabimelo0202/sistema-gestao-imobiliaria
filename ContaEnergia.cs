using static System.Net.Mime.MediaTypeNames;

namespace XGI_2025_2{
	public class ContaEnergia
	{
		const double TarifaBasica = 0.92;
		const double IlumPublica = 2.5/100;
		const double ICMS = 22.0/100;
		const int LimiteIsencao = 90;
		string _mesReferencia;
		int _leituraAtual;
		int _leituraAnterior;

		public ContaEnergia(string mes, int leituraAnterior, int leituraAtual)
		{
            if (leituraAtual <= leituraAnterior)
            {
                throw new ArgumentOutOfRangeException($"A leitura atual {leituraAtual} não pode ser inferior a leitura do mês anterior");
            }
            _leituraAnterior = leituraAnterior;
			_leituraAtual = leituraAtual;
			_mesReferencia = mes;
		}
		private double ValorConsumo()
		{
			return Consumo() * TarifaBasica;
		}

		private double ValorContribuicao()
		{
			return ValorConsumo() * IlumPublica;
		}

		private double ValorICMS(double valorBase)
		{
			return valorBase * ICMS;
		}

		public int Consumo()
		{
			return _leituraAtual - _leituraAnterior;	
		}

		public double ValorConta()
		{
			double valorConta = ValorConsumo();
			if(Consumo() > LimiteIsencao)
			{
				double valorContribuicao = ValorContribuicao();
				valorConta += valorContribuicao;
				valorConta += ValorICMS(valorConta);
			}
			return valorConta;
			
		}

		public ContaEnergia MaisCara(ContaEnergia outra)
		{
			ContaEnergia maisCara = outra;
			if (this.ValorConta() > outra.ValorConta())
				maisCara = this;
			return maisCara;
		}

		public override string ToString()
		{
			return $"Conta de {_mesReferencia} - Leitura atual: {_leituraAtual} - Leitura anterior: {_leituraAnterior}.\n"
					+ $"Consumo: {Consumo()}kWh. Valor da conta: {ValorConta():C2}.";
		}

        
		public override int GetHashCode() {
            return _mesReferencia.GetHashCode();
        }

        
		public override bool Equals(Object obj) {
            ContaEnergia outra = obj as ContaEnergia;
            return GetHashCode() == outra.GetHashCode();
        }
    }
}
