using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XGI_2025_2;

namespace Projeto_POO
{
    public static class LeitorLocacoes
    {
        public static List<Imovel> LerLocacoes(string caminho, LinkedList<Imovel> imoveis)
        {
            if (!File.Exists(caminho))
                throw new FileNotFoundException("Arquivo de locações não encontrado: " + caminho);

            List<Imovel> imoveisProcessados = new List<Imovel>();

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

                    if (partes.Length < 3)
                    {
                        // linha inválida
                    }
                    else
                    {
                        try
                        {
                            int registro = int.Parse(partes[0]);

                            Imovel encontrado = LocalizarImovel(imoveis, registro);

                            if (encontrado != null)
                            {
                                bool jaExiste = false;

                                for (int j = 0; j < imoveisProcessados.Count && !jaExiste; j++)
                                {
                                    if (imoveisProcessados[j].Equals(encontrado))
                                        jaExiste = true;
                                }

                                if (!jaExiste)
                                    imoveisProcessados.Add(encontrado);
                            }
                        }
                        catch (FormatException)
                        {
                            // ignora registro inválido
                        }
                    }
                }
            }

            return imoveisProcessados;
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

