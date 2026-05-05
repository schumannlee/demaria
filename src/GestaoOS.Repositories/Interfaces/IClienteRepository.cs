using System.Collections.Generic;
using GestaoOS.Entities;

namespace GestaoOS.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        void Adicionar(Cliente cliente);
        void Atualizar(Cliente cliente);
        Cliente ObterPorId(int id);
        Cliente ObterPorDocumento(string documento);
        IEnumerable<Cliente> Listar(string nome, string documento, bool? ativo, int limit, int offset);
        bool TemOrdemServicoVinculada(int id);
    }
}