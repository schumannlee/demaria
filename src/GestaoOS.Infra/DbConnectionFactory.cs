using System;
using System.Configuration;
using Npgsql;

namespace GestaoOS.Infra
{
    /// <summary>
    /// Fábrica responsável pela criação de conexões com o PostgreSQL via Npgsql.
    /// Atende ao requisito 4.5 do escopo (Não usar ORM).
    /// </summary>
    public static class DbConnectionFactory
    {
        private static readonly string _connectionString;

        static DbConnectionFactory()
        {
            // Busca a string de conexão no App.config do projeto UI
            var settings = ConfigurationManager.ConnectionStrings["PostgresDb"];
            
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                _connectionString = string.Empty;
            }
            else
            {
                _connectionString = settings.ConnectionString;
            }
        }

        /// <summary>
        /// Cria e retorna uma nova instância de NpgsqlConnection.
        /// O chamador é responsável por abrir e encerrar (usando statement 'using').
        /// </summary>
        public static NpgsqlConnection CreateConnection()
        {
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new Exception("String de conexão 'PostgresDb' não configurada no App.config.");
            }

            return new NpgsqlConnection(_connectionString);
        }
    }
}