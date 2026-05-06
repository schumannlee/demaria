using System;
using System.Collections.Generic;
using System.Linq;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;

namespace GestaoOS.Services
{
    public class ServicoService
    {
        private readonly IServicoRepository _repo;

        public ServicoService(IServicoRepository repo)
        {
            _repo = repo;
        }

        public void Salvar(Servico servico)
        {
            // Validações de Regra de Negócio
            if (string.IsNullOrWhiteSpace(servico.Descricao))
                throw new ArgumentException("A descrição do serviço é obrigatória.");

            if (servico.ValorBase <= 0)
                throw new ArgumentException("O valor base do serviço deve ser maior que zero.");

            // Regra 3.3: Validação do novo campo de imposto
            if (servico.PercentualImposto < 0 || servico.PercentualImposto > 100)
                throw new ArgumentException("O percentual de imposto deve estar entre 0 e 100.");

            if (servico.Id == 0)
            {
                servico.Ativo = true; 
                _repo.Adicionar(servico);
            }
            else
            {
                var existente = _repo.ObterPorId(servico.Id);
                if (existente == null)
                    throw new KeyNotFoundException($"Serviço com ID {servico.Id} não encontrado.");

                _repo.Atualizar(servico);
            }
        }

        public IEnumerable<Servico> ListarTodos()
        {
            return _repo.ListarTodos() ?? new List<Servico>();
        }

        public IEnumerable<Servico> ListarAtivos()
        {
            // Filtra em memória para respeitar a interface simplificada do repositório
            return ListarTodos().Where(s => s.Ativo);
        }

        public Servico ObterPorId(int id)
        {
            if (id <= 0) return null;
            return _repo.ObterPorId(id);
        }

        public void AlterarStatus(int id, bool ativo)
        {
            var servico = _repo.ObterPorId(id);
            if (servico == null)
                throw new KeyNotFoundException("Serviço não encontrado.");

            servico.Ativo = ativo;
            _repo.Atualizar(servico);
        }
    }
}