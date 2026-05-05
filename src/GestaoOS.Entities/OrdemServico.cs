using System;
using System.Collections.Generic;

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
        public int Versao { get; set; } // Controle de concorrência otimista

        public List<OrdemServicoItem> Itens { get; set; }

        public OrdemServico()
        {
            DataAbertura = DateTime.Now;
            Itens = new List<OrdemServicoItem>();
            Versao = 1;
        }
    }
}