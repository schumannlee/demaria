using System;
using System.Linq;
using System.Windows.Forms;
using GestaoOS.Services;
using GestaoOS.Entities;

namespace GestaoOS.UI
{
    public partial class FormServicos : Form
    {
        private readonly ServicoService _service;
        private DataGridView dgvServicos;

        public FormServicos(ServicoService service)
        {
            _service = service;
            dgvServicos = new DataGridView();
            ConfigurarTela();
            CarregarDados();
        }

        private void ConfigurarTela()
        {
            this.Text = "Cadastro de Serviços";
            this.Size = new System.Drawing.Size(700, 450);

            var ts = new ToolStrip();
            ts.Items.Add(new ToolStripButton("Novo Serviço", null, (s, e) => AbrirCadastro()));
            ts.Items.Add(new ToolStripButton("Editar", null, (s, e) => AbrirCadastro(ObterSelecionado())));

            dgvServicos = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            dgvServicos.CellDoubleClick += (s, e) => AbrirCadastro(ObterSelecionado());

            this.Controls.Add(dgvServicos);
            this.Controls.Add(ts);
        }

        private void CarregarDados()
        {
            dgvServicos.DataSource = _service.ListarTodos().ToList();
        }

        private void AbrirCadastro(Servico? s = null)
        {
            using (var frm = new FormCadastroServico(_service, s))
            {
                if (frm.ShowDialog() == DialogResult.OK) CarregarDados();
            }
        }

        private Servico? ObterSelecionado()
        {
            if (dgvServicos.SelectedRows.Count == 0) return null;
            return dgvServicos.SelectedRows[0].DataBoundItem as Servico;
        }
    }
}