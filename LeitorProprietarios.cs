using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XGI_2025_2;

namespace Projeto_POO
{
    public static class LeitorProprietarios
    {
        public static Dictionary<string, Proprietario> LerProprietarios(string caminho, LinkedList<Imovel> imoveis)
        {
            if (!File.Exists(caminho))
                throw new FileNotFoundException("Arquivo de proprietários não encontrado: " + caminho);

            Dictionary<string, Proprietario> proprietarios = new Dictionary<string, Proprietario>();

            string[] linhas = File.ReadAllLines(caminho);

            for (int i = 0; i < linhas.Length; i++)
            {
                string linha = linhas[i];

                if (string.IsNullOrWhiteSpace(linha))
                {
                    // ignora linha vazia
                }
                else
                {
                    linha = linha.Trim().TrimStart('\uFEFF');

                    string[] partes = linha.Split(';');

                    for (int p = 0; p < partes.Length; p++)
                        partes[p] = partes[p].Trim().TrimStart('\uFEFF');

                    if (partes.Length < 2)
                    {
                        // formato inválido
                    }
                    else
                    {
                        string nome = partes[0];
                        string doc = partes[1];

                        Proprietario novo = new Proprietario(nome, doc);

                        if (partes.Length >= 3)
                        {
                            for (int idx = 2; idx < partes.Length; idx++)
                            {
                                string registrosStr = partes[idx];
                                if (string.IsNullOrWhiteSpace(registrosStr))
                                {
                                }
                                else
                                {
                                    string[] regs = registrosStr.Split(new char[] { ',', '|', ';' });

                                    for (int r = 0; r < regs.Length; r++)
                                    {
                                        string regTexto = regs[r].Trim();

                                        try
                                        {
                                            int reg = int.Parse(regTexto);
                                            Imovel imovel = LocalizarImovel(imoveis, reg);

                                            if (imovel != null)
                                                novo.IncluirImovel(imovel);
                                        }
                                        catch (FormatException)
                                        {
                                            // ignora registro inválido
                                        }
                                    }
                                }
                            }
                        }

                        proprietarios[doc] = novo;
                    }
                }
            }

            return proprietarios;
        }

        private static Imovel LocalizarImovel(LinkedList<Imovel> imoveis, int registro)
        {
            Imovel procurado = null;

            for (int i = 0; i < imoveis.Count && procurado == null; i++)
            {
                if (imoveis.ElementAt(i).GetHashCode() == registro)
                    procurado = imoveis.ElementAt(i);
            }

            return procurado;
        }
    }
}
