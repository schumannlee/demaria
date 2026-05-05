using System.Collections.Generic;
using GestaoOS.Entities;

namespace GestaoOS.Repositories.Interfaces
{
    public interface IOrdemServicoRepository
    {
        void Salvar(OrdemServico os, string usuarioAudit);
        OrdemServico ObterPorId(int id);
        IEnumerable<OrdemServico> ListarPaginado(int limit, int offset);
    }
}