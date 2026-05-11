using System.Collections.Generic;
using GestaoOS.Entities;

namespace GestaoOS.Repositories.Interfaces
{
    public interface IOrdemServicoRepository
    {
        void Adicionar(OrdemServico os, string usuarioLogado);
        void Atualizar(OrdemServico os, string usuarioLogado);
        OrdemServico? ObterPorId(int id);
        IEnumerable<OrdemServico> ListarTodas();
        void Deletar(int id);
    }
}