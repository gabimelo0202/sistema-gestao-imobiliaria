using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_POO
{
    public interface IDespesa
    {
        double ValorConta();
        IDespesa MaisCara(IDespesa outra);
    }



}
