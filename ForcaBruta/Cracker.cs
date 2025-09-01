using System;
using System.Diagnostics;

namespace ForcaBruta
{
    public class Cracker
    {
        public static string password = "";
        public static long tentativas = 0;

        // Tenta quebrar senha de tamanho fixo
        public static bool QuebraSenha(int tamanho, string caracteres, Stopwatch cronometro, TimeSpan limite)
        {
            int baseN = caracteres.Length;
            char[] tentativa = new char[tamanho];
            int[] indices = new int[tamanho];

            Stopwatch logTimer = Stopwatch.StartNew(); // para log periódico

            while (true)
            {
                // Verifica tempo limite
                if (cronometro.Elapsed >= limite)
                    return false;

                // Monta tentativa
                for (int i = 0; i < tamanho; i++)
                    tentativa[i] = caracteres[indices[i]];

                tentativas++;
                string tentativaStr = new string(tentativa);

                if (tentativaStr == password)
                    return true;

                // Log periódico a cada 20s
                if (logTimer.ElapsedMilliseconds >= 20000)
                {
                    Console.WriteLine($"Tentativas: {tentativas}, Tempo: {cronometro.Elapsed.TotalSeconds:F2}s");
                    logTimer.Restart();
                }

                // Incrementa "contador" em baseN
                int pos = tamanho - 1;
                while (pos >= 0)
                {
                    indices[pos]++;
                    if (indices[pos] < baseN)
                        break;
                    indices[pos] = 0;
                    pos--;
                }

                if (pos < 0)
                    break; // acabou todas as combinações deste tamanho
            }

            return false;
        }
    }
}
