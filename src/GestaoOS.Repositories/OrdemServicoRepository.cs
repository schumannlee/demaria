using System;
using System.Collections.Generic;
using Npgsql;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;
using GestaoOS.Infra;
using System.Text.Json;

namespace GestaoOS.Repositories
{
    public class OrdemServicoRepository : IOrdemServicoRepository
    {
        public void Salvar(OrdemServico os, string usuarioAudit)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        if (os.Id == 0) 
                            Inserir(os, conn, trans);
                        else 
                            Atualizar(os, conn, trans);

                        RegistrarAuditoria(os, "SAVE", usuarioAudit, conn, trans);
                        
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        private void Inserir(OrdemServico os, NpgsqlConnection conn, NpgsqlTransaction trans)
        {
            string sql = @"INSERT INTO ordens_servico (cliente_id, status, observacao, valor_total, versao) 
                           VALUES (@cliente_id, @status, @observacao, @valor_total, 1) RETURNING id";
            
            using (var cmd = new NpgsqlCommand(sql, conn, trans))
            {
                cmd.Parameters.AddWithValue("cliente_id", os.ClienteId);
                cmd.Parameters.AddWithValue("status", os.Status);
                cmd.Parameters.AddWithValue("observacao", (object)os.Observacao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("valor_total", os.ValorTotal);
                os.Id = (int)cmd.ExecuteScalar();
            }
            InserirItens(os, conn, trans);
        }

        private void Atualizar(OrdemServico os, NpgsqlConnection conn, NpgsqlTransaction trans)
        {
            // Validação de Concorrência Otimista: Versão deve bater
            string sql = @"UPDATE ordens_servico SET status = @status, observacao = @observacao, 
                           valor_total = @valor_total, versao = versao + 1 
                           WHERE id = @id AND versao = @versao_original";

            using (var cmd = new NpgsqlCommand(sql, conn, trans))
            {
                cmd.Parameters.AddWithValue("id", os.Id);
                cmd.Parameters.AddWithValue("status", os.Status);
                cmd.Parameters.AddWithValue("observacao", (object)os.Observacao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("valor_total", os.ValorTotal);
                cmd.Parameters.AddWithValue("versao_original", os.Versao);

                int linhasAfetadas = cmd.ExecuteNonQuery();
                if (linhasAfetadas == 0)
                    throw new Exception("Erro de concorrência: A OS foi alterada por outro usuário.");
            }

            // Limpa itens antigos e insere novos (estratégia simples para teste pleno)
            using (var cmdDel = new NpgsqlCommand("DELETE FROM ordens_servico_itens WHERE ordem_servico_id = @osid", conn, trans))
            {
                cmdDel.Parameters.AddWithValue("osid", os.Id);
                cmdDel.ExecuteNonQuery();
            }
            InserirItens(os, conn, trans);
        }

        private void InserirItens(OrdemServico os, NpgsqlConnection conn, NpgsqlTransaction trans)
        {
            foreach (var item in os.Itens)
            {
                string sql = @"INSERT INTO ordens_servico_itens (ordem_servico_id, servico_id, quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item) 
                               VALUES (@osid, @sid, @qtd, @vun, @imp, @tot)";
                using (var cmd = new NpgsqlCommand(sql, conn, trans))
                {
                    cmd.Parameters.AddWithValue("osid", os.Id);
                    cmd.Parameters.AddWithValue("sid", item.ServicoId);
                    cmd.Parameters.AddWithValue("qtd", item.Quantidade);
                    cmd.Parameters.AddWithValue("vun", item.ValorUnitario);
                    cmd.Parameters.AddWithValue("imp", item.PercentualImpostoAplicado);
                    cmd.Parameters.AddWithValue("tot", item.ValorTotalItem);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void RegistrarAuditoria(OrdemServico os, string operacao, string usuario, NpgsqlConnection conn, NpgsqlTransaction trans)
        {
            string sql = "INSERT INTO auditoria (entidade, id_registro, operacao, usuario, snapshot_json) VALUES (@ent, @id, @op, @user, @json::jsonb)";
            using (var cmd = new NpgsqlCommand(sql, conn, trans))
            {
                cmd.Parameters.AddWithValue("ent", "OrdemServico");
                cmd.Parameters.AddWithValue("id", os.Id);
                cmd.Parameters.AddWithValue("op", operacao);
                cmd.Parameters.AddWithValue("user", usuario);
                cmd.Parameters.AddWithValue("json", JsonSerializer.Serialize(os));
                cmd.ExecuteNonQuery();
            }
        }

        public OrdemServico ObterPorId(int id)
        {
            // Implementação simplificada para o mapeamento
            return null; 
        }

        public IEnumerable<OrdemServico> ListarPaginado(int limit, int offset)
        {
            return new List<OrdemServico>();
        }
    }
}