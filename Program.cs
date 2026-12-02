using System;

namespace AlocacaoHorariosGrafos
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcao = -1;

            while (opcao != 0)
            {
                Console.Clear();
                Console.WriteLine("=================================================================");
                Console.WriteLine("   ALOCACAO DE HORARIOS DE PROVAS - COLORACAO DE GRAFOS (GULOSO) ");
                Console.WriteLine("=================================================================");
                Console.WriteLine("1 - Executar Grafo de Teste 1 (8 disciplinas - Cenario Moderado)");
                Console.WriteLine("2 - Executar Grafo de Teste 2 (8 disciplinas - Cenario Denso)");
                Console.WriteLine("3 - Cadastrar Grafo Manualmente (minimo 8 disciplinas)");
                Console.WriteLine("0 - Sair");
                Console.Write("\nEscolha uma opcao: ");

                string entrada = Console.ReadLine();
                if (!int.TryParse(entrada, out opcao))
                {
                    opcao = -1;
                }

                switch (opcao)
                {
                    case 1:
                        ExecutarCenarioTeste1();
                        Pausar();
                        break;
                    case 2:
                        ExecutarCenarioTeste2();
                        Pausar();
                        break;
                    case 3:
                        ExecutarCadastroManual();
                        Pausar();
                        break;
                    case 0:
                        Console.WriteLine("\nEncerrando aplicacao...");
                        break;
                    default:
                        Console.WriteLine("\nOpcao invalida! Tente novamente.");
                        Pausar();
                        break;
                }
            }
        }

        // =========================================================================
        // CENARIO DE TESTE 1: 8 disciplinas com conflitos moderados
        // =========================================================================
        static void ExecutarCenarioTeste1()
        {
            string[] disciplinas = {
                "Algoritmos em Grafos",
                "Banco de Dados I",
                "Engenharia de Software",
                "Sistemas Operacionais",
                "Redes de Computadores",
                "Calculo II",
                "Estrutura de Dados",
                "Inteligencia Artificial"
            };

            int n = disciplinas.Length;
            int[,] matrizAdjacencia = new int[n, n];

            // Definindo conflitos (arestas nao direcionadas)
            AdicionarConflito(matrizAdjacencia, 0, 1); // Grafos x BD I
            AdicionarConflito(matrizAdjacencia, 0, 6); // Grafos x Estrutura de Dados
            AdicionarConflito(matrizAdjacencia, 1, 2); // BD I x Eng. Software
            AdicionarConflito(matrizAdjacencia, 1, 3); // BD I x Sist. Operacionais
            AdicionarConflito(matrizAdjacencia, 2, 4); // Eng. Software x Redes
            AdicionarConflito(matrizAdjacencia, 3, 4); // Sist. Operacionais x Redes
            AdicionarConflito(matrizAdjacencia, 3, 5); // Sist. Operacionais x Calculo II
            AdicionarConflito(matrizAdjacencia, 5, 6); // Calculo II x Estrutura de Dados
            AdicionarConflito(matrizAdjacencia, 6, 7); // Estrutura de Dados x IA
            AdicionarConflito(matrizAdjacencia, 0, 7); // Grafos x IA

            ProcessarEExibirResultados("GRAFO DE TESTE 1 (CONFLITOS MODERADOS)", disciplinas, matrizAdjacencia);
        }

        // =========================================================================
        // CENARIO DE TESTE 2: 8 disciplinas com alta densidade de conflitos
        // =========================================================================
        static void ExecutarCenarioTeste2()
        {
            string[] disciplinas = {
                "Programacao Web",
                "Arquitetura de Computadores",
                "Seguranca da Informacao",
                "Compiladores",
                "Sistemas Distribuidos",
                "Matematica Discreta",
                "Projeto Integrador",
                "Gestao de Projetos"
            };

            int n = disciplinas.Length;
            int[,] matrizAdjacencia = new int[n, n];

            // Definindo um subgrafo completo de tamanho 4 entre os vertices 0, 1, 2 e 3 (exige no minimo 4 cores)
            AdicionarConflito(matrizAdjacencia, 0, 1);
            AdicionarConflito(matrizAdjacencia, 0, 2);
            AdicionarConflito(matrizAdjacencia, 0, 3);
            AdicionarConflito(matrizAdjacencia, 1, 2);
            AdicionarConflito(matrizAdjacencia, 1, 3);
            AdicionarConflito(matrizAdjacencia, 2, 3);

            // Outros conflitos adicionais
            AdicionarConflito(matrizAdjacencia, 2, 4);
            AdicionarConflito(matrizAdjacencia, 3, 5);
            AdicionarConflito(matrizAdjacencia, 4, 5);
            AdicionarConflito(matrizAdjacencia, 4, 6);
            AdicionarConflito(matrizAdjacencia, 5, 6);
            AdicionarConflito(matrizAdjacencia, 5, 7);
            AdicionarConflito(matrizAdjacencia, 6, 7);
            AdicionarConflito(matrizAdjacencia, 0, 7);

            ProcessarEExibirResultados("GRAFO DE TESTE 2 (ALTA DENSIDADE DE CONFLITOS)", disciplinas, matrizAdjacencia);
        }

        // =========================================================================
        // PARTE 1: CADASTRO MANUAL DO GRAFO (MATRIZ DE ADJACENCIA)
        // =========================================================================
        static void ExecutarCadastroManual()
        {
            Console.Clear();
            Console.WriteLine("=== CADASTRO MANUAL DE DISCIPLINAS E CONFLITOS ===");

            int n = 0;
            while (n < 8)
            {
                Console.Write("Informe a quantidade de disciplinas (minimo 8): ");
                if (!int.TryParse(Console.ReadLine(), out n) || n < 8)
                {
                    Console.WriteLine("Valor invalido. O enunciado exige pelo menos 8 disciplinas.");
                    n = 0;
                }
            }

            string[] disciplinas = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Nome da disciplina [" + i + "]: ");
                string nome = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nome))
                {
                    nome = "Disciplina " + (i + 1);
                }
                disciplinas[i] = nome;
            }

            int[,] matrizAdjacencia = new int[n, n];

            Console.WriteLine("\n--- Cadastro de Conflitos (Arestas) ---");
            Console.WriteLine("Lista de indices das disciplinas:");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("  [" + i + "] - " + disciplinas[i]);
            }

            bool cadastrandoConflitos = true;
            while (cadastrandoConflitos)
            {
                Console.Write("\nDeseja adicionar um conflito entre duas disciplinas? (S/N): ");
                string resp = Console.ReadLine().Trim().ToUpper();

                if (resp == "S")
                {
                    Console.Write("Indice da primeira disciplina (0 a " + (n - 1) + "): ");
                    bool ok1 = int.TryParse(Console.ReadLine(), out int u);

                    Console.Write("Indice da segunda disciplina (0 a " + (n - 1) + "): ");
                    bool ok2 = int.TryParse(Console.ReadLine(), out int v);

                    if (ok1 && ok2 && u >= 0 && u < n && v >= 0 && v < n && u != v)
                    {
                        if (matrizAdjacencia[u, v] == 1)
                        {
                            Console.WriteLine("Aviso: Esse conflito ja foi cadastrado anteriormente.");
                        }
                        else
                        {
                            AdicionarConflito(matrizAdjacencia, u, v);
                            Console.WriteLine("Conflito adicionado: " + disciplinas[u] + " <-> " + disciplinas[v]);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Indices invalidos ou iguais! Tente novamente.");
                    }
                }
                else if (resp == "N")
                {
                    cadastrandoConflitos = false;
                }
                else
                {
                    Console.WriteLine("Opcao invalida. Digite S ou N.");
                }
            }

            ProcessarEExibirResultados("GRAFO CADASTRADO MANUALMENTE", disciplinas, matrizAdjacencia);
        }

        // Adiciona uma aresta nao direcionada na matriz de adjacencia
        static void AdicionarConflito(int[,] matriz, int u, int v)
        {
            matriz[u, v] = 1;
            matriz[v, u] = 1;
        }

        // =========================================================================
        // PARTE 2: ALGORITMO GULOSO DE COLORACAO SEQUENCIAL
        // =========================================================================
        static int[] ColorirGrafoGuloso(int[,] matriz, int n, out int totalCores)
        {
            int[] cores = new int[n];

            // Inicializa todos os vertices sem cor (-1)
            for (int i = 0; i < n; i++)
            {
                cores[i] = -1;
            }

            // Atribui a primeira cor (0) ao primeiro vertice
            cores[0] = 0;

            // Vetor auxiliar para marcar cores indisponiveis pelos vizinhos
            bool[] corDisponivel = new bool[n];

            // Processa os demais vertices sequencialmente
            for (int u = 1; u < n; u++)
            {
                // Inicialmente todas as cores estao disponiveis para o vertice u
                for (int c = 0; c < n; c++)
                {
                    corDisponivel[c] = true;
                }

                // Verifica todos os vizinhos adjacentes a u
                for (int v = 0; v < n; v++)
                {
                    if (matriz[u, v] == 1 && cores[v] != -1)
                    {
                        // A cor usada pelo vizinho v nao pode ser usada por u
                        corDisponivel[cores[v]] = false;
                    }
                }

                // Encontra a menor cor disponivel
                int menorCor = 0;
                while (menorCor < n && !corDisponivel[menorCor])
                {
                    menorCor++;
                }

                cores[u] = menorCor;
            }

            // Calcula o total de cores distintas utilizadas
            int maiorCor = 0;
            for (int i = 0; i < n; i++)
            {
                if (cores[i] > maiorCor)
                {
                    maiorCor = cores[i];
                }
            }

            totalCores = maiorCor + 1;
            return cores;
        }

        // =========================================================================
        // PARTES 2, 3 E 4: EXIBICAO DE METRICAS, TABELA DE HORARIOS E ANALISE
        // =========================================================================
        static void ProcessarEExibirResultados(string titulo, string[] disciplinas, int[,] matriz)
        {
            Console.Clear();
            int n = disciplinas.Length;

            // Contagem de arestas (conflitos)
            int totalArestas = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (matriz[i, j] == 1)
                    {
                        totalArestas++;
                    }
                }
            }

            // Executa a coloracao gulosa
            int totalCores;
            int[] cores = ColorirGrafoGuloso(matriz, n, out totalCores);

            // Cabecalho e Metricas Gerais (Parte 4)
            Console.WriteLine("=================================================================");
            Console.WriteLine(" RESULTADO: " + titulo);
            Console.WriteLine("=================================================================");
            Console.WriteLine("Quantidade de vertices (disciplinas): " + n);
            Console.WriteLine("Quantidade de arestas (conflitos)   : " + totalArestas);
            Console.WriteLine("Quantidade de cores/horarios usados : " + totalCores);

            // Exibicao da Matriz de Adjacencia
            Console.WriteLine("\n--- MATRIZ DE ADJACENCIA (CONFLITOS) ---");
            Console.Write("    ");
            for (int i = 0; i < n; i++)
            {
                Console.Write("V" + i + " ");
            }
            Console.WriteLine();

            for (int i = 0; i < n; i++)
            {
                Console.Write("V" + i + "  ");
                for (int j = 0; j < n; j++)
                {
                    Console.Write(" " + matriz[i, j] + " ");
                }
                Console.WriteLine();
            }

            // Exibicao da Coloracao por Vertice (Parte 2)
            Console.WriteLine("\n--- COLORACAO OBTIDA POR VERTICE ---");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Vertice [" + i + "] " + disciplinas[i].PadRight(30) + " -> Cor " + (cores[i] + 1));
            }

            // Associacao de Cores a Horarios e Exibicao em Tabela (Parte 3)
            string[] horariosDisponiveis = {
                "Segunda-feira - 08:00 as 10:00",
                "Segunda-feira - 10:30 as 12:30",
                "Terca-feira   - 08:00 as 10:00",
                "Terca-feira   - 10:30 as 12:30",
                "Quarta-feira  - 08:00 as 10:00",
                "Quarta-feira  - 10:30 as 12:30",
                "Quinta-feira  - 08:00 as 10:00",
                "Quinta-feira  - 10:30 as 12:30",
                "Sexta-feira   - 08:00 as 10:00",
                "Sexta-feira   - 10:30 as 12:30"
            };

            Console.WriteLine("\n--- TABELA DE ALOCACAO DE HORARIOS ---");
            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine("| Cor   | Horario Alocado                | Disciplinas          |");
            Console.WriteLine("-----------------------------------------------------------------");

            for (int c = 0; c < totalCores; c++)
            {
                string horarioTexto = (c < horariosDisponiveis.Length)
                    ? horariosDisponiveis[c]
                    : "Horario Extra " + (c + 1);

                bool primeiraDoHorario = true;
                for (int i = 0; i < n; i++)
                {
                    if (cores[i] == c)
                    {
                        if (primeiraDoHorario)
                        {
                            Console.WriteLine("| Cor " + (c + 1).ToString().PadRight(2) + "| " + horarioTexto.PadRight(31) + "| " + disciplinas[i].PadRight(21) + "|");
                            primeiraDoHorario = false;
                        }
                        else
                        {
                            Console.WriteLine("|       |                                | " + disciplinas[i].PadRight(21) + "|");
                        }
                    }
                }
                Console.WriteLine("-----------------------------------------------------------------");
            }

            // Verificacao de Conflitos na Alocacao (Parte 4)
            Console.WriteLine("\n--- VERIFICACAO DE CONFLITOS NA ALOCACAO ---");
            int conflitosEncontrados = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (matriz[i, j] == 1 && cores[i] == cores[j])
                    {
                        Console.WriteLine("ERRO: Conflito entre " + disciplinas[i] + " e " + disciplinas[j] + " na Cor " + (cores[i] + 1));
                        conflitosEncontrados++;
                    }
                }
            }

            if (conflitosEncontrados == 0)
            {
                Console.WriteLine("VALIDACAO OK: Nenhum par de disciplinas com conflito foi alocado no mesmo horario.");
            }

            // Breve Analise da Solucao Encontrada (Parte 4)
            Console.WriteLine("\n--- BREVE ANALISE DA SOLUCAO ---");
            double densidade = (2.0 * totalArestas) / (n * (n - 1));
            Console.WriteLine("Densidade do grafo: " + (densidade * 100).ToString("F1") + "% das conexoes possiveis.");
            Console.WriteLine("Reducao de horarios: Sem o uso de grafos, seriam necessarios " + n + " horarios individuais.");
            Console.WriteLine("Com a coloracao gulosa, foi possivel agrupar as provas em " + totalCores + " horarios sem choques.");
            Console.WriteLine("Nota teorica: Como a heuristica gulosa processa os vertices na ordem de cadastro (0 a " + (n - 1) + "),");
            Console.WriteLine("o resultado e valido, mas nao garante o numero cromatico minimo global em grafos mais complexos.");
        }

        static void Pausar()
        {
            Console.WriteLine("\nPressione ENTER para voltar ao menu...");
            Console.ReadLine();
        }
    }
}
