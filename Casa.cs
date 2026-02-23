using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace XGI_2025_2 {
    public class Casa : Imovel {
        private const double PctAluguel = 0.55/100;
        private double _valorSeguro;

        public Casa(int registro, double valor) : base(registro, valor, PctAluguel) {
        }

        public double SetSeguro(double valor) {
            if (valor > 0)
                _valorSeguro = valor;
            return _valorSeguro;
        }

    
        public override double DespesasMes(String mesRef) {
            IDespesa conta = null;
            double despesaMes = _valorSeguro / 12 + ValorIPTU() / 12;
            foreach (IDespesa c in _contas)
            {
                if (conta != null)
                    break;
                if (c.GetHashCode() == mesRef.GetHashCode())
                    conta = c;
            }
            if (conta != null)
                despesaMes += conta.ValorConta();
            return despesaMes;
        }
    }
}
