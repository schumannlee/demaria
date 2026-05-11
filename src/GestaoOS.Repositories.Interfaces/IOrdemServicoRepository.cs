using System.Collections.Generic;
using GestaoOS.Entities;

namespace GestaoOS.Repositories.Interfaces
{
    public interface IServicoRepository
    {
        void Adicionar(Servico servico);
        void Atualizar(Servico servico);
        Servico? ObterPorId(int id);
        IEnumerable<Servico> ListarAtivos();
        void Deletar(int id);
    }
}