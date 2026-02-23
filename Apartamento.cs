using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace XGI_2025_2 {
    public class Apartamento : Imovel {
        private const double PctAluguel = 0.45/100;
        private double _valorCondominio;

        public Apartamento(int registro, double valor) : base(registro, valor, PctAluguel) {
            
        }

        public double SetCondominio(double valor) {
            if (valor > 0)
                _valorCondominio = valor;
            return _valorCondominio;
        }

    
        public override double DespesasMes(String mesRef) {
            IDespesa conta = null;
            double despesaMes = _valorCondominio + ValorIPTU() / 12;
            foreach(IDespesa c in _contas) {
                if(conta != null)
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
