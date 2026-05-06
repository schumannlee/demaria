using System;

namespace GestaoOS.Entities
{
    public class Servico
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal ValorBase { get; set; }
        public decimal PercentualImposto { get; set; }
        public bool Ativo { get; set; }

        public Servico()
        {
            Ativo = true;
            PercentualImposto = 0;
            ValorBase = 0;
        }

        /// <summary>
        /// Valida se as regras de negócio básicas do serviço são atendidas.
        /// Regra 3.2: ValorBase > 0 e PercentualImposto entre 0 e 100.
        /// </summary>
        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Descricao))
                throw new Exception("A descrição do serviço é obrigatória.");

            if (ValorBase <= 0)
                throw new Exception("O valor base deve ser maior que zero.");

            if (PercentualImposto < 0 || PercentualImposto > 100)
                throw new Exception("O percentual de imposto deve estar entre 0 e 100.");
        }
    }
}