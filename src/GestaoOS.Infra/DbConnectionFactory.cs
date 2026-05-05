using System;
using System.Configuration;
using Npgsql;

namespace GestaoOS.Infra
{
    public static class DbConnectionFactory
    {
        // A string de conexão será lida do App.config futuramente
        private static string ConnectionString => 
            ConfigurationManager.ConnectionStrings["PostgresDb"]?.ConnectionString;

        public static NpgsqlConnection CreateConnection()
        {
            if (string.IsNullOrEmpty(ConnectionString))
                throw new InvalidOperationException("String de conexão 'PostgresDb' não encontrada no App.config.");

            return new NpgsqlConnection(ConnectionString);
        }
    }
}