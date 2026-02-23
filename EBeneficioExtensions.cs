using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XGI_2025_2;

namespace Projeto_POO
{
    public static class EBeneficioExtensions
    {
        public static double Valor(this EBeneficio beneficio)
        {
            return beneficio switch
            {
                EBeneficio.PISCINA => 100.0,
                EBeneficio.CHURRASQUEIRA => 80.0,
                EBeneficio.VAGA_ELETRICA => 120.0,
                EBeneficio.ELEVADOR => 50.0, 
                EBeneficio.PORTARIA => 70.0,  
                EBeneficio.AREA_PRIVATIVA => 150.0,
                _ => 0.0
            };
        }
    }
}
