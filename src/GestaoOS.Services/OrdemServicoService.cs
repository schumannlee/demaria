using System;
using System.Linq;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;

namespace GestaoOS.Services
{
    public class OrdemServicoService
    {
        private readonly IOrdemServicoRepository _osRepository;
        private readonly IClienteRepository _clienteRepository;

        public OrdemServicoService(IOrdemServicoRepository osRepository, IClienteRepository clienteRepository)
        {
            _osRepository = osRepository;
            _clienteRepository = clienteRepository;
        }

        public void ProcessarESalvar(OrdemServico os, string usuario)
        {
            // 1. Validação de Regra de Negócio: Cliente Ativo
            var cliente = _clienteRepository.ObterPorId(os.ClienteId);
            if (cliente == null || !cliente.Ativo)
                throw new Exception("Não é possível gerar OS para um cliente inativo ou inexistente.");

            // 2. Validação: Mínimo de 1 item (Requisito 4.4)
            if (os.Itens == null || !os.Itens.Any())
                throw new Exception("A Ordem de Serviço deve conter pelo menos um serviço.");

            // 3. Cálculos Automáticos (Requisito 4.1)
            os.ValorTotal = 0;
            foreach (var item in os.Itens)
            {
                // Cálculo por item: (Qtd * Valor) + Imposto
                decimal subtotal = item.Quantidade * item.ValorUnitario;
                item.ValorTotalItem = subtotal + (subtotal * (item.PercentualImpostoAplicado / 100));
                
                os.ValorTotal += item.ValorTotalItem;
            }

            // 4. Persistência
            _osRepository.Salvar(os, usuario);
        }
    }
}