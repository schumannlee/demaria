using System;
using System.Text.RegularExpressions;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;

namespace GestaoOS.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public void Salvar(Cliente cliente)
        {
            // 1. Limpeza e Validação de Documento (Requisito 3.1)
            cliente.Documento = Regex.Replace(cliente.Documento, @"[^\d]", "");
            
            if (!ValidarDocumento(cliente.Documento, cliente.Tipo))
                throw new Exception($"O {cliente.Tipo} informado é inválido.");

            // 2. Verificação de Duplicidade
            var existente = _clienteRepository.ObterPorDocumento(cliente.Documento);
            if (existente != null && existente.Id != cliente.Id)
                throw new Exception("Já existe um cliente cadastrado com este documento.");

            // 3. Persistência
            if (cliente.Id == 0)
                _clienteRepository.Adicionar(cliente);
            else
                _clienteRepository.Atualizar(cliente);
        }

        public void Inativar(int id)
        {
            // 4. Regra de Integridade (Requisito 3.1 - Não excluir, apenas inativar)
            var cliente = _clienteRepository.ObterPorId(id);
            if (cliente == null) throw new Exception("Cliente não encontrado.");

            cliente.Ativo = false;
            _clienteRepository.Atualizar(cliente);
        }

        private bool ValidarDocumento(string doc, string tipo)
        {
            // Validação simplificada para o teste técnico
            if (tipo == "Fisica") return doc.Length == 11;
            if (tipo == "Juridica") return doc.Length == 14;
            return false;
        }
    }
}