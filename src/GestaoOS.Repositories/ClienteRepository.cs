using System;
using System.Collections.Generic;
using Npgsql;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;
using GestaoOS.Infra;

namespace GestaoOS.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        public void Adicionar(Cliente cliente)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO clientes (nome, documento, tipo, email, telefone, data_cadastro, ativo) 
                               VALUES (@nome, @documento, @tipo, @email, @telefone, @data_cadastro, @ativo)";
                
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nome", cliente.Nome);
                    cmd.Parameters.AddWithValue("documento", cliente.Documento);
                    cmd.Parameters.AddWithValue("tipo", cliente.Tipo);
                    cmd.Parameters.AddWithValue("email", (object)cliente.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("telefone", (object)cliente.Telefone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("data_cadastro", cliente.DataCadastro);
                    cmd.Parameters.AddWithValue("ativo", cliente.Ativo);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Atualizar(Cliente cliente)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = @"UPDATE clientes SET nome = @nome, documento = @documento, tipo = @tipo, 
                               email = @email, telefone = @telefone, ativo = @ativo WHERE id = @id";
                
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", cliente.Id);
                    cmd.Parameters.AddWithValue("nome", cliente.Nome);
                    cmd.Parameters.AddWithValue("documento", cliente.Documento);
                    cmd.Parameters.AddWithValue("tipo", cliente.Tipo);
                    cmd.Parameters.AddWithValue("email", (object)cliente.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("telefone", (object)cliente.Telefone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("ativo", cliente.Ativo);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Cliente ObterPorId(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM clientes WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) return Map(reader);
                    }
                }
            }
            return null;
        }

        public Cliente ObterPorDocumento(string documento)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM clientes WHERE documento = @documento";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("documento", documento);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) return Map(reader);
                    }
                }
            }
            return null;
        }

        public IEnumerable<Cliente> Listar(string nome, string documento, bool? ativo, int limit, int offset)
        {
            var lista = new List<Cliente>();
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = @"SELECT * FROM clientes WHERE 1=1 
                               AND (@nome IS NULL OR nome ILIKE @nome) 
                               AND (@documento IS NULL OR documento = @documento) 
                               AND (@ativo IS NULL OR ativo = @ativo)
                               ORDER BY nome LIMIT @limit OFFSET @offset";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nome", string.IsNullOrEmpty(nome) ? (object)DBNull.Value : $"%{nome}%");
                    cmd.Parameters.AddWithValue("documento", string.IsNullOrEmpty(documento) ? (object)DBNull.Value : documento);
                    cmd.Parameters.AddWithValue("ativo", ativo.HasValue ? (object)ativo.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("limit", limit);
                    cmd.Parameters.AddWithValue("offset", offset);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) lista.Add(Map(reader));
                    }
                }
            }
            return lista;
        }

        public bool TemOrdemServicoVinculada(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = "SELECT EXISTS(SELECT 1 FROM ordens_servico WHERE cliente_id = @id)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    return (bool)cmd.ExecuteScalar();
                }
            }
        }

        private Cliente Map(NpgsqlDataReader reader)
        {
            return new Cliente
            {
                Id = Convert.ToInt32(reader["id"]),
                Nome = reader["nome"].ToString(),
                Documento = reader["documento"].ToString(),
                Tipo = reader["tipo"].ToString(),
                Email = reader["email"]?.ToString(),
                Telefone = reader["telefone"]?.ToString(),
                DataCadastro = Convert.ToDateTime(reader["data_cadastro"]),
                Ativo = Convert.ToBoolean(reader["ativo"])
            };
        }
    }
}