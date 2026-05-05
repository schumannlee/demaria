using System;
using System.Collections.Generic;
using Npgsql;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;
using GestaoOS.Infra;

namespace GestaoOS.Repositories
{
    public class ServicoRepository : IServicoRepository
    {
        public void Adicionar(Servico servico)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = "INSERT INTO servicos (nome, valor_base, percentual_imposto, ativo) VALUES (@nome, @valor_base, @percentual_imposto, @ativo)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nome", servico.Nome);
                    cmd.Parameters.AddWithValue("valor_base", servico.ValorBase);
                    cmd.Parameters.AddWithValue("percentual_imposto", servico.PercentualImposto);
                    cmd.Parameters.AddWithValue("ativo", servico.Ativo);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Atualizar(Servico servico)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = "UPDATE servicos SET nome = @nome, valor_base = @valor_base, percentual_imposto = @percentual_imposto, ativo = @ativo WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", servico.Id);
                    cmd.Parameters.AddWithValue("nome", servico.Nome);
                    cmd.Parameters.AddWithValue("valor_base", servico.ValorBase);
                    cmd.Parameters.AddWithValue("percentual_imposto", servico.PercentualImposto);
                    cmd.Parameters.AddWithValue("ativo", servico.Ativo);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Servico ObterPorId(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM servicos WHERE id = @id";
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

        public IEnumerable<Servico> ListarAtivos()
        {
            var lista = new List<Servico>();
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM servicos WHERE ativo = true ORDER BY nome";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) lista.Add(Map(reader));
                    }
                }
            }
            return lista;
        }

        private Servico Map(NpgsqlDataReader reader)
        {
            return new Servico
            {
                Id = Convert.ToInt32(reader["id"]),
                Nome = reader["nome"].ToString(),
                ValorBase = Convert.ToDecimal(reader["valor_base"]),
                PercentualImposto = Convert.ToDecimal(reader["percentual_imposto"]),
                Ativo = Convert.ToBoolean(reader["ativo"])
            };
        }
    }
}