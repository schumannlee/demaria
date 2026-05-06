using System;
using System.Collections.Generic;
using System.Linq;

namespace GestaoOS.Entities
{
    public class OrdemServico
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataConclusao { get; set; }
        public string Status { get; set; }
        public string Observacao { get; set; }
        public decimal ValorTotal { get; set; }
        public int Versao { get; set; }

        public List<OrdemServicoItem> Itens { get; set; }

        public OrdemServico()
        {
            DataAbertura = DateTime.Now;
            Status = "ABERTA";
            Observacao = string.Empty;
            Itens = new List<OrdemServicoItem>();
            Versao = 1;
        }

        /// <summary>
        /// Recalcula o valor total da OS somando todos os itens.
        /// Regra 3.3: ValorTotal da OS deve ser recalculado a cada alteração.
        /// </summary>
        public void RecalcularValorTotal()
        {
            if (Itens != null && Itens.Any())
            {
                foreach (var item in Itens)
                {
                    item.CalcularTotal();
                }
                ValorTotal = Itens.Sum(i => i.ValorTotalItem);
            }
            else
            {
                ValorTotal = 0;
            }
        }

        /// <summary>
        /// Valida as condições para conclusão.
        /// Regra 3.3: Não permitir concluir OS com valor total = 0.
        /// </summary>
        public void ValidarConclusao()
        {
            if (ValorTotal <= 0)
                throw new Exception("Não é permitido concluir uma Ordem de Serviço com valor total zerado.");
            
            if (ClienteId <= 0)
                throw new Exception("Uma Ordem de Serviço deve ter um cliente vinculado.");
        }
    }
}