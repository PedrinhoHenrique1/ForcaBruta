using System;
using System.Diagnostics;
using ForcaBruta;

namespace ForcaBruta
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Ataque de Força Bruta ===");

            Console.Write("\nDigite a senha alvo: ");
            Cracker.password = Console.ReadLine();

            // Conjunto de caracteres (exemplo: só números)
            string caracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            TimeSpan limite = TimeSpan.FromMinutes(10);
            Stopwatch cronometro = Stopwatch.StartNew();

            Cracker.tentativas = 0;
            bool encontrada = false;

            // tenta de 1 até N caracteres
            for (int tamanho = 1; tamanho <= Cracker.password.Length; tamanho++)
            {
                encontrada = Cracker.QuebraSenha(tamanho, caracteres, cronometro, limite);

                if (encontrada)
                    break;

                if (cronometro.Elapsed >= limite)
                {
                    Console.WriteLine($"\n⏹ Tempo limite de {limite.TotalMinutes} minutos atingido antes de tentar tamanho {tamanho}");
                    break;
                }
            }

            cronometro.Stop();

            Console.WriteLine("\n=== Resultado ===");
            if (encontrada)
            {
                Console.WriteLine($"✅ Senha encontrada: {Cracker.password}");
                Console.WriteLine($"Tentativas: {Cracker.tentativas}");
                Console.WriteLine($"Tempo gasto: {cronometro.Elapsed.TotalSeconds:F2} segundos");
            }
            else
            {
                Console.WriteLine("⏹ Senha não encontrada dentro do limite de tempo.");
                Console.WriteLine($"Tentativas até agora: {Cracker.tentativas}");
                Console.WriteLine($"Tempo decorrido: {cronometro.Elapsed.TotalSeconds / 60:F2} minutos");

                // Estimativa precisa do tempo restante
                long restantes = (long)Math.Pow(caracteres.Length, Cracker.password.Length) - Cracker.tentativas;
                double estimativaSegundos = Cracker.tentativas > 0
                    ? cronometro.Elapsed.TotalSeconds / Cracker.tentativas * restantes
                    : 0;

                Console.WriteLine($"🔮 Estimativa para completar {Cracker.password.Length} caracteres: ~{estimativaSegundos / 60:F2} minutos");
            }

            Console.ReadKey();
        }
    }
}
