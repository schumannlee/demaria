using System;
using System.Collections.Generic;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;

namespace GestaoOS.Services
{
    public class ServicoService
    {
        private readonly IServicoRepository _servicoRepository;

        public ServicoService(IServicoRepository servicoRepository)
        {
            _servicoRepository = servicoRepository;
        }

        public void Salvar(Servico servico)
        {
            if (string.IsNullOrWhiteSpace(servico.Nome))
                throw new Exception("O nome do serviço é obrigatório.");

            if (servico.ValorBase < 0)
                throw new Exception("O valor base não pode ser negativo.");

            if (servico.Id == 0)
                _servicoRepository.Adicionar(servico);
            else
                _servicoRepository.Atualizar(servico);
        }

        public IEnumerable<Servico> ListarAtivos()
        {
            return _servicoRepository.ListarAtivos();
        }
    }
}