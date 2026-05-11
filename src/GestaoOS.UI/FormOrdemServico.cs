using System;
using System.Windows.Forms;
using GestaoOS.Repositories.Interfaces;

namespace GestaoOS.UI
{
    public class FormOrdemServico : Form
    {
        private readonly IOrdemServicoRepository _osRepo;
        private readonly IClienteRepository _clienteRepo;
        private readonly IServicoRepository _servicoRepo;

        public FormOrdemServico(IOrdemServicoRepository osRepo, IClienteRepository clienteRepo, IServicoRepository servicoRepo)
        {
            _osRepo = osRepo;
            _clienteRepo = clienteRepo;
            _servicoRepo = servicoRepo;
            this.Text = "Nova Ordem de Serviço";
            this.Size = new System.Drawing.Size(600, 400);
            // Componentes internos podem ser adicionados conforme a necessidade
        }
    }
}