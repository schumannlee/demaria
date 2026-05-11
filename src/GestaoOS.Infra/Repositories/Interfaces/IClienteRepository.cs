using System.Collections.Generic;
using GestaoOS.Entities;

namespace GestaoOS.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        void Adicionar(Cliente cliente);
        void Atualizar(Cliente cliente);
        Cliente? ObterPorId(int id);
        IEnumerable<Cliente> ObterTodos();
        void Deletar(int id);
    }
}