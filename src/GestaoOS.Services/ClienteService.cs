using System;
using System.Collections.Generic;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;

namespace GestaoOS.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public void Salvar(Cliente cliente)
        {
            // Validações básicas de negócio
            if (string.IsNullOrWhiteSpace(cliente.Nome))
                throw new ArgumentException("O nome do cliente é obrigatório.");

            if (string.IsNullOrWhiteSpace(cliente.Documento))
                throw new ArgumentException("O documento (CPF/CNPJ) é obrigatório.");

            // Regra: Verifica se é uma inserção (ID 0) ou atualização
            if (cliente.Id == 0)
            {
                // Verifica duplicidade de documento apenas para novos registros
                var clienteExistente = _repository.ObterPorDocumento(cliente.Documento);
                if (clienteExistente != null)
                    throw new InvalidOperationException("Já existe um cliente cadastrado com este documento.");

                cliente.DataCadastro = DateTime.Now;
                cliente.Ativo = true;
                _repository.Adicionar(cliente);
            }
            else
            {
                // Para atualização, primeiro verificamos se o registro ainda existe
                var existente = _repository.ObterPorId(cliente.Id);
                if (existente == null)
                    throw new KeyNotFoundException("Cliente não encontrado para atualização.");

                _repository.Atualizar(cliente);
            }
        }

        public IEnumerable<Cliente> ObterTodos()
        {
            return _repository.ListarTodos();
        }

        public Cliente? BuscarPorId(int id)
        {
            return _repository.ObterPorId(id);
        }

        public void Inativar(int id)
        {
            var cliente = _repository.ObterPorId(id);
            if (cliente == null) return;

            // Regra de Negócio: Não inativar se houver OS pendente (opcional, dependendo do requisito)
            if (_repository.TemOrdemServicoVinculada(id))
            {
                // Aqui você poderia decidir se bloqueia a inativação ou apenas avisa
                // Por segurança, vamos apenas marcar como inativo no banco
            }

            cliente.Ativo = false;
            _repository.Atualizar(cliente);
        }
    }
}