using System;
using System.Collections.Generic;
using System.Linq;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;

namespace GestaoOS.Services
{
    public class OrdemServicoService
    {
        private readonly IOrdemServicoRepository _osRepo;
        private readonly IClienteRepository _clienteRepo;
        private readonly IServicoRepository _servicoRepo;

        public OrdemServicoService(
            IOrdemServicoRepository osRepo, 
            IClienteRepository clienteRepo,
            IServicoRepository servicoRepo)
        {
            _osRepo = osRepo;
            _clienteRepo = clienteRepo;
            _servicoRepo = servicoRepo;
        }

        public void Salvar(OrdemServico os)
        {
            // Na ausência de um sistema de identidade, usamos "SISTEMA" para a auditoria
            ProcessarESalvar(os, "SISTEMA");
        }

        public void ProcessarESalvar(OrdemServico os, string usuarioLogado)
        {
            // 1. Validações de Integridade
            if (os.ClienteId <= 0)
                throw new ArgumentException("Um cliente válido deve ser selecionado.");

            if (os.Itens == null || !os.Itens.Any())
                throw new InvalidOperationException("A Ordem de Serviço deve ter pelo menos um item.");

            var cliente = _clienteRepo.ObterPorId(os.ClienteId);
            if (cliente == null || !cliente.Ativo)
                throw new InvalidOperationException("Cliente inexistente ou inativo.");

            // 2. Processamento Financeiro e de Impostos (Regra 3.3)
            CalcularFinanceiro(os);

            // 3. Persistência
            if (os.Id == 0)
            {
                os.Status = "ABERTA";
                os.DataAbertura = DateTime.Now;
                _osRepo.Adicionar(os, usuarioLogado);
            }
            else
            {
                var existente = _osRepo.ObterPorId(os.Id);
                if (existente == null)
                    throw new KeyNotFoundException("Ordem de Serviço não encontrada.");
                
                if (existente.Status == "FINALIZADA" || existente.Status == "CANCELADA")
                    throw new InvalidOperationException($"Não é permitido alterar uma OS com status {existente.Status}.");

                // Preservar a versão original para a concorrência otimista (Regra 4.2)
                os.Versao = existente.Versao;

                _osRepo.Atualizar(os, usuarioLogado);
            }
        }

        private void CalcularFinanceiro(OrdemServico os)
        {
            foreach (var item in os.Itens)
            {
                var servicoInfo = _servicoRepo.ObterPorId(item.ServicoId);
                if (servicoInfo == null)
                    throw new Exception($"Serviço ID {item.ServicoId} não localizado para cálculo.");

                if (item.Quantidade <= 0) item.Quantidade = 1;

                // Aplica o imposto cadastrado no serviço (Regra 3.3)
                item.PercentualImpostoAplicado = servicoInfo.PercentualImposto;
                
                decimal subtotal = item.Quantidade * item.ValorUnitario;
                decimal valorImposto = subtotal * (item.PercentualImpostoAplicado / 100);
                
                item.ValorTotalItem = subtotal + valorImposto;
            }

            os.ValorTotal = os.Itens.Sum(i => i.ValorTotalItem);
        }

        public IEnumerable<OrdemServico> ListarTodas()
        {
            return _osRepo.ListarTodas() ?? new List<OrdemServico>();
        }

        public OrdemServico ObterPorId(int id)
        {
            return _osRepo.ObterPorId(id);
        }
    }
}