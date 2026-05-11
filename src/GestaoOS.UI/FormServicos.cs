using System;
using System.Linq;
using System.Windows.Forms;
using GestaoOS.Services;
using GestaoOS.Entities;

namespace GestaoOS.UI
{
    public class FormServicos : Form
    {
        private readonly ServicoService _service;
        private DataGridView dgvServicos;
        private ToolStrip toolStrip;

        public FormServicos(ServicoService service)
        {
            _service = service;
            // Inicialização para evitar aviso CS8618
            dgvServicos = new DataGridView();
            toolStrip = new ToolStrip();
            
            ConfigurarComponentes();
            CarregarDados();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Gestão de Serviços";
            this.Size = new System.Drawing.Size(700, 450);
            this.StartPosition = FormStartPosition.CenterParent;

            // Barra de Ferramentas
            toolStrip = new ToolStrip();
            var btnNovo = new ToolStripButton("Novo Serviço", null, BtnNovo_Click);
            var btnAtualizar = new ToolStripButton("Atualizar Lista", null, (s, e) => CarregarDados());
            toolStrip.Items.Add(btnNovo);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(btnAtualizar);

            // Grid de Serviços
            dgvServicos = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = System.Drawing.Color.WhiteSmoke
            };

            // Evento para editar
            dgvServicos.CellDoubleClick += DgvServicos_CellDoubleClick;

            this.Controls.Add(dgvServicos);
            this.Controls.Add(toolStrip);
        }

        private void CarregarDados()
        {
            try
            {
                // Buscamos via Service para garantir a lógica de negócio
                var lista = _service.ListarTodos().ToList();
                dgvServicos.DataSource = lista;

                if (dgvServicos.Columns.Count > 0)
                {
                    if (dgvServicos.Columns["Id"] != null) dgvServicos.Columns["Id"].Width = 50;
                    if (dgvServicos.Columns["PrecoUnitario"] != null) 
                        dgvServicos.Columns["PrecoUnitario"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar serviços: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNovo_Click(object? sender, EventArgs e)
        {
            // Nota: Criaremos o FormCadastroServico a seguir
            using (var frm = new FormCadastroServico(_service, null))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CarregarDados();
            }
        }

        private void DgvServicos_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var servico = dgvServicos.Rows[e.RowIndex].DataBoundItem as Servico;
            if (servico != null)
            {
                using (var frm = new FormCadastroServico(_service, servico))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        CarregarDados();
                }
            }
        }
    }
}