using System;
using System.Collections.Generic;
using System.Text.Json;
using Npgsql;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;
using GestaoOS.Infra;

namespace GestaoOS.Repositories
{
    public class OrdemServicoRepository : IOrdemServicoRepository
    {
        public void Adicionar(OrdemServico os, string usuarioLogado)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        const string sqlOs = @"INSERT INTO ordens_servico (cliente_id, status, observacao, valor_total, data_abertura, versao) 
                                             VALUES (@cid, @status, @obs, @total, @data, @versao) RETURNING id";
                        
                        using (var cmd = new NpgsqlCommand(sqlOs, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("cid", os.Id == 0 ? os.ClienteId : os.ClienteId); 
                            cmd.Parameters.AddWithValue("status", os.Status.ToUpper());
                            cmd.Parameters.AddWithValue("obs", (object)os.Observacao ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("total", os.ValorTotal);
                            cmd.Parameters.AddWithValue("data", os.DataAbertura);
                            cmd.Parameters.AddWithValue("versao", 1);
                            
                            os.Id = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        InserirItens(conn, trans, os);
                        RegistrarAuditoria(conn, trans, os, "INSERT", usuarioLogado);

                        trans.Commit();
                    }
                    catch { trans.Rollback(); throw; }
                }
            }
        }

        public void Atualizar(OrdemServico os, string usuarioLogado)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Regra 4.2: Concorrência Otimista verificando a versão atual
                        const string sql = @"UPDATE ordens_servico 
                                             SET status = @status, observacao = @obs, valor_total = @total, versao = versao + 1 
                                             WHERE id = @id AND versao = @versaoOriginal";

                        using (var cmd = new NpgsqlCommand(sql, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("id", os.Id);
                            cmd.Parameters.AddWithValue("status", os.Status.ToUpper());
                            cmd.Parameters.AddWithValue("obs", (object)os.Observacao ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("total", os.ValorTotal);
                            cmd.Parameters.AddWithValue("versaoOriginal", os.Versao);

                            int linhasAfetadas = cmd.ExecuteNonQuery();
                            if (linhasAfetadas == 0)
                                throw new Exception("Erro de concorrência: A Ordem de Serviço foi alterada por outro usuário.");
                        }

                        // Atualização simples de itens: Remove e reinsere (Padrão para sistemas desktop sem TrackChanges)
                        using (var cmdDel = new NpgsqlCommand("DELETE FROM ordens_servico_itens WHERE ordem_servico_id = @oid", conn, trans))
                        {
                            cmdDel.Parameters.AddWithValue("oid", os.Id);
                            cmdDel.ExecuteNonQuery();
                        }

                        InserirItens(conn, trans, os);
                        RegistrarAuditoria(conn, trans, os, "UPDATE", usuarioLogado);

                        trans.Commit();
                    }
                    catch { trans.Rollback(); throw; }
                }
            }
        }

        private void InserirItens(NpgsqlConnection conn, NpgsqlTransaction trans, OrdemServico os)
        {
            if (os.Itens == null) return;

            const string sqlItem = @"INSERT INTO ordens_servico_itens 
                                    (ordem_servico_id, servico_id, quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item)
                                    VALUES (@oid, @sid, @qtd, @val, @imp, @tot)";

            foreach (var item in os.Itens)
            {
                using (var cmdItem = new NpgsqlCommand(sqlItem, conn, trans))
                {
                    cmdItem.Parameters.AddWithValue("oid", os.Id);
                    cmdItem.Parameters.AddWithValue("sid", item.ServicoId);
                    cmdItem.Parameters.AddWithValue("qtd", item.Quantidade);
                    cmdItem.Parameters.AddWithValue("val", item.ValorUnitario);
                    cmdItem.Parameters.AddWithValue("imp", item.PercentualImpostoAplicado);
                    cmdItem.Parameters.AddWithValue("tot", item.ValorTotalItem);
                    cmdItem.ExecuteNonQuery();
                }
            }
        }

        public OrdemServico ObterPorId(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                const string sql = "SELECT * FROM ordens_servico WHERE id = @id";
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

        private void RegistrarAuditoria(NpgsqlConnection conn, NpgsqlTransaction trans, OrdemServico os, string operacao, string usuario)
        {
            const string sql = @"INSERT INTO auditoria (entidade, id_registro, operacao, usuario, snapshot_json, data_evento) 
                               VALUES ('OrdemServico', @id, @op, @usr, @json::jsonb, @data)";
            
            using (var cmd = new NpgsqlCommand(sql, conn, trans))
            {
                cmd.Parameters.AddWithValue("id", os.Id);
                cmd.Parameters.AddWithValue("op", operacao);
                cmd.Parameters.AddWithValue("usr", usuario);
                cmd.Parameters.AddWithValue("json", JsonSerializer.Serialize(os));
                cmd.Parameters.AddWithValue("data", DateTime.Now);
                cmd.ExecuteNonQuery();
            }
        }

        private OrdemServico Map(NpgsqlDataReader reader)
        {
            return new OrdemServico
            {
                Id = Convert.ToInt32(reader["id"]),
                ClienteId = Convert.ToInt32(reader["cliente_id"]),
                Status = reader["status"].ToString(),
                Observacao = reader["observacao"]?.ToString(),
                ValorTotal = Convert.ToDecimal(reader["valor_total"]),
                DataAbertura = Convert.ToDateTime(reader["data_abertura"]),
                Versao = Convert.ToInt32(reader["versao"])
            };
        }
        
        // Métodos ListarTodas e Deletar seguem a lógica padrão conforme sua implementação anterior.
    }
}