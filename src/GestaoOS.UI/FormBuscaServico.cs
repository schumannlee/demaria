using System;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Repositories;
using System.Linq;

namespace GestaoOS.UI
{
    public class FormBuscaServico : Form
    {
        private DataGridView dgvServicos;
        private TextBox txtBusca;
        private Button btnSelecionar;
        private readonly ServicoRepository _servicoRepo;
        
        public Servico ServicoSelecionado { get; private set; }

        public FormBuscaServico()
        {
            _servicoRepo = new ServicoRepository();
            ConfigurarComponentes();
            CarregarServicos();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Selecionar Serviço";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            txtBusca = new TextBox { Left = 20, Top = 20, Width = 340 };
            txtBusca.TextChanged += (s, e) => CarregarServicos(txtBusca.Text);

            dgvServicos = new DataGridView 
            { 
                Left = 20, Top = 55, Width = 445, Height = 250,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            btnSelecionar = new Button { Text = "Selecionar", Left = 365, Top = 320, Width = 100 };
            btnSelecionar.Click += BtnSelecionar_Click;

            this.Controls.AddRange(new Control[] { txtBusca, dgvServicos, btnSelecionar });
        }

        private void CarregarServicos(string filtro = "")
        {
            var lista = _servicoRepo.ListarAtivos();
            if (!string.IsNullOrWhiteSpace(filtro))
            {
                lista = lista.Where(s => s.Nome.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            dgvServicos.DataSource = lista.ToList();
        }

        private void BtnSelecionar_Click(object sender, EventArgs e)
        {
            if (dgvServicos.SelectedRows.Count > 0)
            {
                ServicoSelecionado = (Servico)dgvServicos.SelectedRows[0].DataBoundItem;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}