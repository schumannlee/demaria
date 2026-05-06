using System;

namespace GestaoOS.Entities
{
    public class OrdemServicoItem
    {
        public int Id { get; set; }
        public int OrdemServicoId { get; set; }
        public int ServicoId { get; set; }
        public decimal Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal PercentualImpostoAplicado { get; set; }
        public decimal ValorTotalItem { get; set; }

        // Propriedade auxiliar para exibição em Grid, se necessário
        public string DescricaoServico { get; set; } = string.Empty;

        /// <summary>
        /// Calcula o valor total do item baseando-se na regra 3.3:
        /// ValorTotalItem = (Quantidade × ValorUnitario) + imposto
        /// </summary>
        public void CalcularTotal()
        {
            decimal subtotal = Quantidade * ValorUnitario;
            decimal valorImposto = subtotal * (PercentualImpostoAplicado / 100);
            ValorTotalItem = subtotal + valorImposto;
        }
    }
}