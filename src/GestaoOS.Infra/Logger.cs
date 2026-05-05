using System;
using System.IO;

namespace GestaoOS.Infra
{
    public static class Logger
    {
        private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

        public static void LogError(Exception ex, string contexto = "")
        {
            try
            {
                if (!Directory.Exists(LogPath))
                    Directory.CreateDirectory(LogPath);

                string fileName = $"log_{DateTime.Now:yyyyMMdd}.txt";
                string fullPath = Path.Combine(LogPath, fileName);

                string message = $"[{DateTime.Now:HH:mm:ss}] ERROR | Contexto: {contexto}{Environment.NewLine}" +
                                 $"Mensagem: {ex.Message}{Environment.NewLine}" +
                                 $"Stack Trace: {ex.StackTrace}{Environment.NewLine}" +
                                 new string('-', 50) + Environment.NewLine;

                File.AppendAllText(fullPath, message);
            }
            catch
            {
                // Falha silenciosa para não derrubar a aplicação ao tentar logar
            }
        }
    }
}