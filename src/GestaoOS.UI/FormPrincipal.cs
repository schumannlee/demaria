using System;
using System.Windows.Forms;
using GestaoOS.Services;

namespace GestaoOS.UI
{
    public partial class FormPrincipal : Form
    {
        private readonly ClienteService _clienteService;
        private readonly ServicoService _servicoService;
        private readonly OrdemServicoService _osService;

        public FormPrincipal(
            ClienteService clienteService, 
            ServicoService servicoService, 
            OrdemServicoService osService)
        {
            InitializeComponent();
            _clienteService = clienteService;
            _servicoService = servicoService;
            _osService = osService;
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            // Passamos o serviço necessário para o formulário de listagem/cadastro
            var frm = new FormClientes(_clienteService);
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnServicos_Click(object sender, EventArgs e)
        {
            var frm = new FormServicos(_servicoService);
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnNovaOS_Click(object sender, EventArgs e)
        {
            // O formulário de OS precisa de múltiplos serviços para funcionar
            var frm = new FormGerarOS(_osService, _clienteService, _servicoService);
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnListarOS_Click(object sender, EventArgs e)
        {
            var frm = new FormListagemOS(_osService);
            frm.MdiParent = this;
            frm.Show();
        }
    }
}