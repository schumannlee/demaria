using System;
using System.Linq;
using System.Windows.Forms;
using GestaoOS.Services;
using GestaoOS.Entities;

namespace GestaoOS.UI
{
    public class FormClientes : Form
    {
        private readonly ClienteService _service;
        private DataGridView dgvClientes;
        private ToolStrip toolStrip;

        public FormClientes(ClienteService service)
        {
            _service = service;
            ConfigurarComponentes();
            CarregarDados();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Gestão de Clientes";
            this.Size = new System.Drawing.Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            // Barra de Ferramentas
            toolStrip = new ToolStrip();
            var btnNovo = new ToolStripButton("Novo Cliente", null, BtnNovo_Click);
            var btnAtualizar = new ToolStripButton("Atualizar Lista", null, (s, e) => CarregarDados());
            toolStrip.Items.Add(btnNovo);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(btnAtualizar);

            // Grid
            dgvClientes = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = System.Drawing.Color.White
            };

            // Evento para editar ao dar clique duplo
            dgvClientes.CellDoubleClick += DgvClientes_CellDoubleClick;

            this.Controls.Add(dgvClientes);
            this.Controls.Add(toolStrip);
        }

        private void CarregarDados()
        {
            try
            {
                var dados = _service.ObterTodos().ToList();
                dgvClientes.DataSource = dados;

                // Ajuste de cabeçalhos
                if (dgvClientes.Columns.Count > 0)
                {
                    if (dgvClientes.Columns["Id"] != null) dgvClientes.Columns["Id"].Width = 50;
                    if (dgvClientes.Columns["Ativo"] != null) dgvClientes.Columns["Ativo"].Width = 60;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar clientes: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNovo_Click(object? sender, EventArgs e)
        {
            using (var frm = new FormCadastroCliente(_service, null))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CarregarDados();
            }
        }

        private void DgvClientes_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var cliente = dgvClientes.Rows[e.RowIndex].DataBoundItem as Cliente;
            if (cliente != null)
            {
                using (var frm = new FormCadastroCliente(_service, cliente))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        CarregarDados();
                }
            }
        }
    }
}