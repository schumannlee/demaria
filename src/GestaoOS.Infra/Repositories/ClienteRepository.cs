using System.Collections.Generic;
using System.Linq;
using GestaoOS.Entities;
using GestaoOS.Repositories.Interfaces;

namespace GestaoOS.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private static readonly List<Cliente> _clientes = new List<Cliente>();
        private static int _proximoId = 1;

        public void Adicionar(Cliente cliente)
        {
            cliente.Id = _proximoId++;
            _clientes.Add(cliente);
        }

        public void Atualizar(Cliente cliente)
        {
            var index = _clientes.FindIndex(c => c.Id == cliente.Id);
            if (index != -1)
            {
                _clientes[index] = cliente;
            }
        }

        public Cliente? ObterPorId(int id)
        {
            return _clientes.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Cliente> ObterTodos()
        {
            return _clientes.ToList();
        }

        public void Deletar(int id)
        {
            var cliente = ObterPorId(id);
            if (cliente != null) _clientes.Remove(cliente);
        }
    }
}