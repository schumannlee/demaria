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
                const string sql = @"INSERT INTO servicos (descricao, valor_base, percentual_imposto, ativo) 
                                     VALUES (@desc, @valor, @imposto, @ativo)";
                
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("desc", servico.Descricao);
                    cmd.Parameters.AddWithValue("valor", servico.ValorBase);
                    cmd.Parameters.AddWithValue("imposto", servico.PercentualImposto);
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
                const string sql = @"UPDATE servicos 
                                     SET descricao = @desc, valor_base = @valor, 
                                         percentual_imposto = @imposto, ativo = @ativo 
                                     WHERE id = @id";
                
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", servico.Id);
                    cmd.Parameters.AddWithValue("desc", servico.Descricao);
                    cmd.Parameters.AddWithValue("valor", servico.ValorBase);
                    cmd.Parameters.AddWithValue("imposto", servico.PercentualImposto);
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
                const string sql = "SELECT * FROM servicos WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        return reader.Read() ? Map(reader) : null;
                    }
                }
            }
        }

        public IEnumerable<Servico> ListarTodos()
        {
            var lista = new List<Servico>();
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                const string sql = "SELECT * FROM servicos ORDER BY descricao ASC";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(Map(reader));
                        }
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
                Descricao = reader["descricao"].ToString(),
                ValorBase = Convert.ToDecimal(reader["valor_base"]),
                PercentualImposto = Convert.ToDecimal(reader["percentual_imposto"]),
                Ativo = Convert.ToBoolean(reader["ativo"])
            };
        }
    }
}