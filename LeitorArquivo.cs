using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Projeto_POO;
using XGI_2025_2;

namespace Projeto_POO
{
    public static class LeitorArquivo
    {
        public static List<Imovel> LerArquivo(string caminho)
        {
            if (!File.Exists(caminho))
                throw new FileNotFoundException("Arquivo não encontrado: " + caminho);

            List<Imovel> imoveis = new List<Imovel>();
            string[] linhas = File.ReadAllLines(caminho);

            int i = 0;

            while (i < linhas.Length)
            {
                string linhaImovel = linhas[i];

                if (linhaImovel != null)
                    linhaImovel = linhaImovel.Trim().TrimStart('\uFEFF');

                i++;

                if (linhaImovel == "")
                {
                    // pula linha vazia
                }
                else
                {
                    string[] partes = linhaImovel.Split(';');

                    // tira espaços de cada parte
                    for (int p = 0; p < partes.Length; p++)
                    {
                        partes[p] = partes[p].Trim().TrimStart('\uFEFF');
                    }

                    int tipo = int.Parse(partes[0]);
                    int registro = int.Parse(partes[1]);
                    double valorVenda = double.Parse(partes[2], CultureInfo.InvariantCulture);
                    int qtdContas = int.Parse(partes[3]);
                    string mesAtual = partes[4];

                    Imovel imovel;

                    if (tipo == 1)
                    {
                        imovel = new Apartamento(registro, valorVenda);
                    }
                    else if (tipo == 2)
                    {
                        imovel = new Casa(registro, valorVenda);
                    }
                    else
                    {
                        throw new FormatException("Tipo de imóvel inválido na linha: " + linhaImovel);
                    }

                    int contasLidas = 0;

                    while (contasLidas < qtdContas && i < linhas.Length)
                    {
                        string linhaConta = linhas[i];

                        if (linhaConta != null)
                            linhaConta = linhaConta.Trim().TrimStart('\uFEFF');

                        i++;

                        if (linhaConta != "")
                        {
                            string[] partesConta = linhaConta.Split(';');

                            for (int c = 0; c < partesConta.Length; c++)
                            {
                                partesConta[c] = partesConta[c].Trim().TrimStart('\uFEFF');
                            }

                            int leituraAnterior = int.Parse(partesConta[0]);
                            int leituraAtual = int.Parse(partesConta[1]);

                            // cria conta com o mes correto
                            ContaEnergia conta = new ContaEnergia(mesAtual, leituraAnterior, leituraAtual);
                            imovel.RegistrarConta(conta);

                            // avança 1 mes
                            string[] mm = mesAtual.Split('/');
                            int mes = int.Parse(mm[0]);
                            int ano = int.Parse(mm[1]);

                            mes++;
                            if (mes > 12)
                            {
                                mes = 1;
                                ano++;
                            }

                            mesAtual = mes.ToString("D2") + "/" + ano.ToString();

                            contasLidas++;
                        }
                    }

                    imoveis.Add(imovel);
                }
            }

            return imoveis;
        }
    }
}
