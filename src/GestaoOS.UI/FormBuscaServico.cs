using System;
using System.Windows.Forms;
using GestaoOS.Repositories.Interfaces;
using GestaoOS.Entities;

namespace GestaoOS.UI
{
    public class FormBuscaServico : Form
    {
        private readonly IServicoRepository _repo;
        private DataGridView dgvServicos;
        private Button btnSelecionar;
        public Servico? ServicoSelecionado { get; private set; }

        public FormBuscaServico(IServicoRepository repo)
        {
            _repo = repo;
            ConfigurarComponentes();
            CarregarServicos();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Buscar Serviço";
            this.Size = new System.Drawing.Size(500, 350);
            this.StartPosition = FormStartPosition.CenterParent;

            dgvServicos = new DataGridView { Dock = DockStyle.Top, Height = 250, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
            btnSelecionar = new Button { Text = "Selecionar", Dock = DockStyle.Fill, Height = 40 };
            btnSelecionar.Click += BtnSelecionar_Click;

            this.Controls.Add(btnSelecionar);
            this.Controls.Add(dgvServicos);
        }

        private void CarregarServicos() => dgvServicos.DataSource = _repo.ListarAtivos();

        private void BtnSelecionar_Click(object? sender, EventArgs e)
        {
            if (dgvServicos.CurrentRow?.DataBoundItem is Servico s)
            {
                ServicoSelecionado = s;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}