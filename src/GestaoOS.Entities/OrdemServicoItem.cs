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

        // Propriedade de navegação (opcional para facilitar exibição)
        public string ServicoNome { get; set; }
    }
}