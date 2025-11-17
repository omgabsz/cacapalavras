using System;
using System.Collections.Generic;

class CacaPalavras
{
    static void Main()
    {
        Random rand = new Random();
        char[,] grade = new char[10, 10];

        List<string> palavras = new List<string>
        {
            "CSHARP", "LOGICA", "CODIGO", "MOUSE", "TECLADO",
            "JAVA", "PYTHON", "ALUNO", "PROF", "GRAU"
        };

        List<string> dicas = new List<string>
        {
            "Linguagem de programação da Microsoft",
            "Habilidade de raciocínio",
            "Conjunto de instruções para computador",
            "Dispositivo de entrada usado com computador",
            "Teclado do computador",
            "Linguagem de programação popular",
            "Linguagem usada para inteligência artificial",
            "Pessoa que estuda na escola",
            "Pessoa que ensina",
            "Escola tecnica"
        };

        List<string> palavrasEncontradas = new List<string>();

        // Gera grade com letras aleatórias
        for (int l = 0; l < 10; l++)
            for (int c = 0; c < 10; c++)
                grade[l, c] = (char)rand.Next('A', 'Z' + 1);

        // Insere palavras na grade
        Dictionary<string, (int linha, int coluna, int direcao)> posicoes =
            new Dictionary<string, (int, int, int)>();

        for (int idx = 0; idx < palavras.Count; idx++)
        {
            string palavra = palavras[idx];
            bool inserida = false;
            while (!inserida)
            {
                int direcao = rand.Next(2); // 0 = horizontal, 1 = vertical
                int linha = rand.Next(10);
                int coluna = rand.Next(10);

                if (direcao == 0 && coluna + palavra.Length <= 10)
                {
                    for (int i = 0; i < palavra.Length; i++)
                        grade[linha, coluna + i] = palavra[i];
                    posicoes[palavra] = (linha, coluna, direcao);
                    inserida = true;
                }
                else if (direcao == 1 && linha + palavra.Length <= 10)
                {
                    for (int i = 0; i < palavra.Length; i++)
                        grade[linha + i, coluna] = palavra[i];
                    posicoes[palavra] = (linha, coluna, direcao);
                    inserida = true;
                }
            }
        }

        int pontos = 0;
        int tentativas = 10;

        while (palavrasEncontradas.Count < palavras.Count && tentativas > 0)
        {
            Console.Clear();

            Console.WriteLine("\n===== CAÇA-PALAVRAS =====\n");

            // Mostrar dicas com palavras descobertas
            Console.WriteLine("Dicas:");
            for (int i = 0; i < dicas.Count; i++)
            {
                string palavraEncontrada = palavrasEncontradas.Contains(palavras[i]) ? $" → {palavras[i]}" : "";
                Console.WriteLine($"- {dicas[i]}{palavraEncontrada}");
            }
            Console.WriteLine();

            // Mostrar grade com cores
            for (int l = 0; l < 10; l++)
            {
                for (int c = 0; c < 10; c++)
                {
                    bool colorido = false;
                    foreach (var palavra in palavrasEncontradas)
                    {
                        var (linha, coluna, direcao) = posicoes[palavra];
                        for (int i = 0; i < palavra.Length; i++)
                        {
                            int li = direcao == 0 ? linha : linha + i;
                            int co = direcao == 0 ? coluna + i : coluna;
                            if (li == l && co == c)
                            {
                                colorido = true;
                                break;
                            }
                        }
                        if (colorido) break;
                    }

                    if (colorido) Console.ForegroundColor = ConsoleColor.Green;
                    else Console.ResetColor();

                    Console.Write(grade[l, c] + " ");
                }
                Console.WriteLine();
            }
            Console.ResetColor();

            Console.WriteLine($"\nTentativas restantes: {tentativas}");
            Console.Write("Digite uma palavra: ");
            string entrada = Console.ReadLine().Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("Entrada inválida!");
                Console.ReadKey();
                continue;
            }

            if (palavras.Contains(entrada) && !palavrasEncontradas.Contains(entrada))
            {
                palavrasEncontradas.Add(entrada);
                pontos++;
                Console.WriteLine($"✔ Boa! Você encontrou {entrada} (+1 ponto)");
            }
            else
            {
                Console.WriteLine("❌ Palavra errada ou já encontrada.");
                tentativas--;
            }

            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        Console.Clear();
        Console.WriteLine("\n===== FIM DO JOGO =====");
        if (tentativas == 0)
            Console.WriteLine("Você ficou sem tentativas! GAME OVER!");
        else
            Console.WriteLine("PARABÉNS! Você encontrou todas as palavras!");

        // Mostrar todas as palavras no final
        Console.WriteLine("\nPalavras escondidas eram:");
        Console.WriteLine(string.Join(", ", palavras));
        Console.WriteLine($"Pontuação final: {pontos}");
    }
}
