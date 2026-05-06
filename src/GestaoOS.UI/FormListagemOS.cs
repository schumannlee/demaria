using System;
using System.Linq;
using System.Windows.Forms;
using GestaoOS.Services;
using GestaoOS.Entities;

namespace GestaoOS.UI
{
    public class FormListagemOS : Form
    {
        private readonly OrdemServicoService _osService;
        private readonly ClienteService _clienteService;
        private readonly ServicoService _servicoService;
        private DataGridView dgvOrdens;
        private ToolStrip toolStrip;

        public FormListagemOS(OrdemServicoService osService, ClienteService clienteService, ServicoService servicoService)
        {
            _osService = osService;
            _clienteService = clienteService;
            _servicoService = servicoService;
            
            dgvOrdens = new DataGridView();
            toolStrip = new ToolStrip();

            ConfigurarComponentes();
            CarregarDados();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Controle de Ordens de Serviço";
            this.Size = new System.Drawing.Size(950, 550);
            this.StartPosition = FormStartPosition.CenterParent;

            toolStrip = new ToolStrip();
            var btnNovo = new ToolStripButton("Nova OS", null, BtnNovo_Click);
            var btnAtualizar = new ToolStripButton("Atualizar Lista", null, (s, e) => CarregarDados());
            
            toolStrip.Items.Add(btnNovo);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(btnAtualizar);

            dgvOrdens = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = System.Drawing.Color.WhiteSmoke
            };

            dgvOrdens.CellDoubleClick += DgvOrdens_CellDoubleClick;

            this.Controls.Add(dgvOrdens);
            this.Controls.Add(toolStrip);
        }

        private void CarregarDados()
        {
            try
            {
                var lista = _osService.ListarTodas().ToList();
                dgvOrdens.DataSource = null;
                dgvOrdens.DataSource = lista;

                if (dgvOrdens.Columns.Count > 0)
                {
                    if (dgvOrdens.Columns["Id"] != null) dgvOrdens.Columns["Id"].Width = 60;
                    if (dgvOrdens.Columns["ValorTotal"] != null) 
                        dgvOrdens.Columns["ValorTotal"].DefaultCellStyle.Format = "C2";
                    if (dgvOrdens.Columns["DataAbertura"] != null)
                        dgvOrdens.Columns["DataAbertura"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    
                    // Oculta campos técnicos e coleções para não poluir o grid
                    string[] ocultar = { "Versao", "Itens" };
                    foreach (var col in ocultar)
                        if (dgvOrdens.Columns[col] != null) dgvOrdens.Columns[col].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar lista: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNovo_Click(object? sender, EventArgs e)
        {
            using (var frm = new FormGerarOS(_osService, _clienteService, _servicoService))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CarregarDados();
            }
        }

        private void DgvOrdens_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var osSimples = dgvOrdens.Rows[e.RowIndex].DataBoundItem as OrdemServico;
            if (osSimples != null)
            {
                // Busca a OS completa (com itens e versão atualizada do banco)
                var osCompleta = _osService.ObterPorId(osSimples.Id);
                
                using (var frm = new FormGerarOS(_osService, _clienteService, _servicoService, osCompleta))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        CarregarDados();
                }
            }
        }
    }
}