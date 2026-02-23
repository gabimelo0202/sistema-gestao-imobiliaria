using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Projeto_POO;
using XGI_2025_2;

namespace XGI_2025_2
{
    internal class Program
    {
        static LinkedList<Imovel> imoveis = new LinkedList<Imovel>();
        static LinkedList<Proprietario> proprietarios = new LinkedList<Proprietario>();

        /**
         * Lê um inteiro, mostrando uma mensagem para o usuário
         * 
         * @param mensagem Mensagem a ser mostrada
         * @return O inteiro digitado pelo usuário, ou -1 em caso
         *         de leitura inválida.
         */
        static int LerInteiro(string mensagem)
        {
            Console.Write(mensagem + ": ");
            try
            {
                return int.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                return -1;
            }
        }

        /// <summary>
        /// Lê um número decimal da entrada do usuário.
        /// </summary>
        /// <param name="mensagem">Mensagem a ser exibida ao usuário</param>
        /// <returns>O double digitado pelo usuário, ou -1 em caso de erro</returns>
        static double LerDouble(string mensagem)
        {
            Console.Write(mensagem + ": ");
            try
            {
                return double.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                return -1;
            }
        }

        /// <summary>
        /// Lê uma string da entrada do usuário.
        /// </summary>
        /// <param name="mensagem">Mensagem a ser exibida ao usuário</param>
        /// <returns>A string digitada pelo usuário</returns>
        static string LerString(string mensagem)
        {
            Console.Write(mensagem + ": ");
            return Console.ReadLine();
        }

        /// <summary>
        /// Pausa a execução do programa até que o usuário pressione Enter.
        /// </summary>
        static void Pausa()
        {
            Console.WriteLine("Tecle Enter para continuar.");
            Console.ReadLine();
        }

        /// <summary>
        /// Limpa a tela e exibe o cabeçalho do sistema.
        /// </summary>
        static void Cabecalho()
        {
            Console.Clear();
            Console.WriteLine("App XGI v3.0 - Sprint 3\n================");
        }

        /// <summary>
        /// Exibe o menu principal do sistema e retorna a opção escolhida.
        /// </summary>
        /// <returns>Número da opção escolhida pelo usuário</returns>
        static int ExibirMenuPrincipal()
        {
            Cabecalho();
            Console.WriteLine("1 - Cadastrar imóveis");
            Console.WriteLine("2 - Cadastrar contas e associar a um imóvel");
            Console.WriteLine("3 - Listar imóveis");
            Console.WriteLine("=============================");
            Console.WriteLine("4 - Cadastrar proprietário");
            Console.WriteLine("5 - Associar imóvel a proprietário");
            Console.WriteLine("=============================");
            Console.WriteLine("6 - Cadastrar conta de ÁGUA (NOVO)");
            Console.WriteLine("7 - Cadastrar contrato de aluguel (NOVO)");
            Console.WriteLine("8 - Ver resultado financeiro proprietário (NOVO)");
            Console.WriteLine("9 - Carregar dados dos arquivos CSV (NOVO)");
            Console.WriteLine("=============================");
            Console.WriteLine("0 - Finalizar");
            return LerInteiro("Digite sua escolha");
        }

        /// <summary>
        /// Realiza o cadastro de um novo imóvel no sistema.
        /// Solicita os dados do imóvel e o adiciona à lista de imóveis.
        /// </summary>
        static void CadastrarImovel()
        {
            Cabecalho();
            Console.WriteLine("Cadastro de Imóveis");
            Console.WriteLine("=============================");
            Imovel novoImovel = criarImovel();
            if (novoImovel != null)
            {
                imoveis.AddLast(novoImovel);
                Console.WriteLine("Imóvel cadastrado com sucesso!");
                Console.WriteLine("Registro: " + novoImovel.GetHashCode());
            }
            else
            {
                Console.WriteLine("Erro ao cadastrar imóvel!");
            }
        }

        /// <summary>
        /// Cria um novo imóvel com base nos dados fornecidos pelo usuário.
        /// </summary>
        /// <returns>Objeto Imovel criado (Apartamento ou Casa), ou null em caso de erro</returns>
        static Imovel? criarImovel()
        {
            int registro = LerInteiro("Digite o registro do imóvel");
            double valor = LerDouble("Digite o valor do imóvel");
            Console.WriteLine("\n1 - Apartamento");
            Console.WriteLine("2 - Casa");
            int tipo = LerInteiro("Escolha o tipo do imóvel");
            Imovel? imovel = tipo switch
            {
                1 => criarApartamento(registro, valor),
                2 => criarCasa(registro, valor),
                _ => null
            };
            return imovel;
        }

        /// <summary>
        /// Cria um novo apartamento com os dados fornecidos.
        /// </summary>
        /// <param name="registro">Número de registro do apartamento</param>
        /// <param name="valor">Valor de venda do apartamento</param>
        /// <returns>Objeto Apartamento criado</returns>
        private static Imovel criarApartamento(int registro, double valor)
        {
            double condo = LerDouble("Valor do condomínio");
            Apartamento apto = new Apartamento(registro, valor);
            apto.SetCondominio(condo);
            return apto;
        }

        /// <summary>
        /// Cria uma nova casa com os dados fornecidos.
        /// </summary>
        /// <param name="registro">Número de registro da casa</param>
        /// <param name="valor">Valor de venda da casa</param>
        /// <returns>Objeto Casa criado</returns>
        private static Imovel criarCasa(int registro, double valor)
        {
            double seguro = LerDouble("Valor do seguro");
            Casa casa = new Casa(registro, valor);
            casa.SetSeguro(seguro);
            return casa;
        }

        /// <summary>
        /// Adiciona benefícios a um imóvel de forma recursiva.
        /// Permite que o usuário adicione múltiplos benefícios até escolher "Nenhum".
        /// </summary>
        /// <param name="imovel">Imóvel ao qual os benefícios serão adicionados</param>
        static void AdicionarBeneficios(Imovel imovel)
        {
            Cabecalho();
            Console.WriteLine($"Cadastro de benefícios do imóvel {imovel.GetHashCode()}");
            string[] nomes = Enum.GetNames<EBeneficio>();
            int i = 1;
            foreach (string nome in nomes)
            {
                Console.WriteLine($"{i} - {nomes[i - 1]}.");
                i++;
            }
            Console.WriteLine("0 - Nenhum.");
            int opcao = LerInteiro("Digite sua opção");
            if (opcao != 0 && opcao <= nomes.Length)
            {
                imovel.IncluirBeneficio(Enum.GetValues<EBeneficio>()[opcao - 1]);
                AdicionarBeneficios(imovel);
            }
        }

        /// <summary>
        /// Cadastra uma nova conta de energia no sistema.
        /// Solicita os dados da conta e a associa a um imóvel.
        /// </summary>
        static void CadastrarConta()
        {
            Cabecalho();
            Console.WriteLine("Cadastro de Contas");
            Console.WriteLine("=============================");
            string mesRef = LerString("Digite o mês de referência (MM/AAAA)");
            int leituraAnterior = LerInteiro("Digite a leitura anterior");
            int leituraAtual = LerInteiro("Digite a leitura atual");

            ContaEnergia novaConta = new ContaEnergia(mesRef, leituraAnterior, leituraAtual);

            Console.WriteLine("Conta cadastrada com sucesso!");
            Console.WriteLine(novaConta);
            Pausa();
            AssociarImovel(novaConta);
        }

        /// <summary>
        /// Associa uma conta de energia a um imóvel específico.
        /// </summary>
        /// <param name="novaConta">Conta de energia a ser associada</param>
        static void AssociarImovel(ContaEnergia novaConta)
        {
            Cabecalho();
            Console.WriteLine("Associação de Contas a Imóveis");
            Imovel procurado = LocalizarImovel();

            if (procurado == null)
            {
                Console.WriteLine("Não há imóvel com este registro. Conta descartada.");
            }
            else
            {
                procurado.RegistrarConta(novaConta);
                Console.WriteLine("Conta registrada para imóvel.");
                Console.WriteLine(procurado);
            }
        }

        /// <summary>
        /// Cadastra uma nova conta de água no sistema.
        /// Solicita os dados da conta e a associa diretamente a um imóvel.
        /// </summary>
        static void CadastrarContaAgua()
        {
            Cabecalho();
            Console.WriteLine("Cadastro de Conta de ÁGUA");
            Console.WriteLine("=============================");

            int registro = LerInteiro("Digite o registro do imóvel");
            Imovel imovel = LocalizarImovelPorRegistro(registro);

            if (imovel == null)
            {
                Console.WriteLine("Não há imóvel com este registro. Conta descartada.");
                return;
            }

            string mesRef = LerString("Digite o mês de referência (MM/AA)");
            int leituraAnterior = LerInteiro("Digite a leitura anterior (m³)");
            int leituraAtual = LerInteiro("Digite a leitura atual (m³)");

            try
            {
                ContaAgua novaConta = new ContaAgua(mesRef, leituraAtual, leituraAnterior);
                imovel.RegistrarConta(novaConta);
                Console.WriteLine("Conta de água cadastrada com sucesso!");
                Console.WriteLine(novaConta.Resumo());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao cadastrar conta: " + ex.Message);
            }
        }

        /// <summary>
        /// Cadastra um novo contrato de aluguel para um imóvel.
        /// Solicita o período do contrato e registra no imóvel especificado.
        /// </summary>
        static void CadastrarContratoAluguel()
        {
            Cabecalho();
            Console.WriteLine("Cadastro de Contrato de Aluguel");
            Console.WriteLine("=============================");

            int registro = LerInteiro("Digite o registro do imóvel");
            Imovel imovel = LocalizarImovelPorRegistro(registro);

            if (imovel == null)
            {
                Console.WriteLine("Imóvel não encontrado!");
                return;
            }

            int mesInicio = LerInteiro("Mês de início (1-12)");
            int anoInicio = LerInteiro("Ano de início (ex: 24 para 2024)");
            int mesFim = LerInteiro("Mês de fim (1-12)");
            int anoFim = LerInteiro("Ano de fim (ex: 24 para 2024)");

            try
            {
                DateTime inicioContrato = new DateTime(2000 + anoInicio, mesInicio, 1);
                DateTime fimContrato = new DateTime(2000 + anoFim, mesFim, 28);

                ContratoAluguel contrato = new ContratoAluguel(imovel, inicioContrato, fimContrato);

                imovel.RegistrarContrato(contrato);

                Console.WriteLine("\nContrato cadastrado com sucesso!");
                Console.WriteLine($"Período: {mesInicio:D2}/{anoInicio} até {mesFim:D2}/{anoFim}");
                Console.WriteLine($"Valor do aluguel: {contrato.ValorAluguel():C2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao cadastrar contrato: " + ex.Message);
            }
        }

        /// <summary>
        /// Exibe o resultado financeiro de um proprietário.
        /// Mostra tanto o resultado mensal quanto o resultado acumulado desde uma data inicial.
        /// </summary>
        static void ExibirResultadoFinanceiroProprietario()
        {
            Cabecalho();

            if (proprietarios.Count == 0)
            {
                Console.WriteLine("Nenhum proprietário cadastrado.");
                Pausa();
                return;
            }

            Proprietario p = LocalizarProprietario();

            if (p == null)
            {
                Console.WriteLine("Proprietário não encontrado.");
                Pausa();
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"=== RESULTADO FINANCEIRO DE {p.Getnome()} ===\n");

            // Resultado mensal
            string mesRef = LerString("Mês de referência para resultado mensal (MM/AA)");
            double resultadoMes = p.ResultadoEm(mesRef);

            Console.WriteLine($"\nResultado no mês {mesRef}: {resultadoMes:C2}");
            if (resultadoMes >= 0)
                Console.WriteLine("→ LUCRO");
            else
                Console.WriteLine("→ PREJUÍZO");

            // Resultado acumulado
            Console.WriteLine();
            string mesInicio = LerString("Mês inicial para resultado acumulado (MM/AA)");
            double resultadoAcumulado = p.ResultadoDesde(mesInicio);

            Console.WriteLine($"\nResultado acumulado desde {mesInicio} até hoje: {resultadoAcumulado:C2}");
            if (resultadoAcumulado >= 0)
                Console.WriteLine("→ LUCRO ACUMULADO");
            else
                Console.WriteLine("→ PREJUÍZO ACUMULADO");
        }

        /// <summary>
        /// Carrega os dados iniciais do sistema a partir de arquivos CSV.
        /// Carrega imóveis, proprietários e contratos de aluguel.
        /// </summary>
        static void CarregarDadosCSV()
        {
            try
            {
                Cabecalho();
                Console.WriteLine("Carregando dados dos arquivos CSV...\n");

                // Carrega imóveis
                List<Imovel> imoveisCarregados = LeitorArquivo.LerArquivo("imoveis.csv");
                foreach (var im in imoveisCarregados)
                    imoveis.AddLast(im);

                // Carrega proprietários e associa imóveis
                Dictionary<string, Proprietario> dicionarioProprietarios =
                    LeitorProprietarios.LerProprietarios("proprietarios.csv", imoveis);

                foreach (var prop in dicionarioProprietarios.Values)
                    proprietarios.AddLast(prop);

                // Carrega contratos de aluguel
                List<Imovel> imoveisComContrato = LeitorLocacoes.LerLocacoes("contratos.csv", imoveis);

                Console.WriteLine($"✓ {imoveis.Count} imóveis carregados");
                Console.WriteLine($"✓ {proprietarios.Count} proprietários carregados");
                Console.WriteLine($"✓ Contratos associados aos imóveis");
                Console.WriteLine("\nDados carregados com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao carregar arquivos: " + ex.Message);
                Console.WriteLine("Verifique se os arquivos existem no diretório correto.");
            }
        }

        /// <summary>
        /// Localiza um imóvel pelo seu registro, solicitando o ID ao usuário.
        /// </summary>
        /// <returns>Objeto Imovel encontrado, ou null se não encontrado</returns>
        static Imovel LocalizarImovel()
        {
            Cabecalho();
            Console.WriteLine("Localizar imóvel");
            Console.WriteLine("=============================");
            int idImovel = LerInteiro("Digite o ID do imóvel");

            Imovel procurado = null;
            for (int i = 0; i < imoveis.Count && procurado == null; i++)
            {
                if (imoveis.ElementAt(i).GetHashCode() == idImovel)
                {
                    procurado = imoveis.ElementAt(i);
                }
            }

            return procurado;
        }

        /// <summary>
        /// Localiza um imóvel pelo seu número de registro.
        /// </summary>
        /// <param name="registro">Número de registro do imóvel</param>
        /// <returns>Objeto Imovel encontrado, ou null se não encontrado</returns>
        static Imovel LocalizarImovelPorRegistro(int registro)
        {
            Imovel procurado = null;
            for (int i = 0; i < imoveis.Count && procurado == null; i++)
            {
                if (imoveis.ElementAt(i).GetHashCode() == registro)
                {
                    procurado = imoveis.ElementAt(i);
                }
            }
            return procurado;
        }

        /// <summary>
        /// Lista todos os imóveis cadastrados no sistema.
        /// </summary>
        static void ListarImoveis()
        {
            Console.WriteLine("Imóveis Cadastrados");
            Console.WriteLine("=============================");
            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
            }
            else
            {
                foreach (Imovel imovel in imoveis)
                {
                    Console.WriteLine("Registro: " + imovel.GetHashCode());
                }
            }
        }

        /// <summary>
        /// Cadastra um novo proprietário no sistema.
        /// Solicita nome e documento do proprietário.
        /// </summary>
        static void CadastrarProprietario()
        {
            Cabecalho();
            Console.WriteLine("Cadastro de Proprietário");
            Console.WriteLine("=============================");
            string nome = LerString("Nome");
            string doc = LerString("Documento");

            Proprietario proprietario = new Proprietario(nome, doc);
            proprietarios.AddLast(proprietario);

            Console.WriteLine("Cadastrado com sucesso: " + proprietario);
            Pausa();
        }

        /// <summary>
        /// Localiza um proprietário pelo seu documento.
        /// </summary>
        /// <returns>Objeto Proprietario encontrado, ou null se não encontrado</returns>
        static Proprietario LocalizarProprietario()
        {
            Cabecalho();
            Console.WriteLine("Localizar proprietário");
            Console.WriteLine("=============================");
            String doc = LerString("Digite o documento do proprietário");

            Proprietario procurado = null;
            for (int i = 0; i < proprietarios.Count && procurado == null; i++)
            {
                if (proprietarios.ElementAt(i).GetHashCode() == doc.GetHashCode())
                {
                    procurado = proprietarios.ElementAt(i);
                }
            }

            return procurado;
        }

        /// <summary>
        /// Associa um imóvel a um proprietário.
        /// Solicita a localização do imóvel e depois do proprietário.
        /// </summary>
        static void AssociarProprietarios()
        {
            Cabecalho();
            Console.WriteLine("Associação de Imóvel a Proprietário");

            Imovel imovel = LocalizarImovel();
            AssociarProprietario(imovel);
        }

        /// <summary>
        /// Associa um imóvel específico a um proprietário.
        /// </summary>
        /// <param name="imovel">Imóvel a ser associado</param>
        static void AssociarProprietario(Imovel imovel)
        {
            Cabecalho();
            Console.WriteLine("Associação de Imóvel a Proprietário");

            Proprietario procurado = LocalizarProprietario();

            if (procurado == null)
            {
                Console.WriteLine("Não há pessoa com este registro.");
            }
            else
            {
                procurado.IncluirImovel(imovel);
                Console.WriteLine($"Imóvel {imovel.GetHashCode()} registrado para o proprietário {procurado.GetHashCode()}");
                Console.WriteLine(procurado);
            }
        }

        /// <summary>
        /// Método principal do programa.
        /// Exibe o menu e processa as opções escolhidas pelo usuário.
        /// </summary>
        /// <param name="args">Argumentos da linha de comando</param>
        static void Main(string[] args)
        {
            int opcao = -1;
            do
            {
                opcao = ExibirMenuPrincipal();
                switch (opcao)
                {
                    case 1:
                        CadastrarImovel();
                        break;
                    case 2:
                        CadastrarConta();
                        break;
                    case 3:
                        ListarImoveis();
                        break;
                    case 4:
                        CadastrarProprietario();
                        break;
                    case 5:
                        AssociarProprietarios();
                        break;
                    case 6:
                        CadastrarContaAgua();
                        break;
                    case 7:
                        CadastrarContratoAluguel();
                        break;
                    case 8:
                        ExibirResultadoFinanceiroProprietario();
                        break;
                    case 9:
                        CarregarDadosCSV();
                        break;
                }
                Pausa();
            } while (opcao != 0);
            Console.WriteLine("FLW VLW OBG VLT SMP.");
        }
    }
}