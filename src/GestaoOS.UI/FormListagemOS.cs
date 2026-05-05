using System;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Services;
using GestaoOS.Repositories;
using System.Linq;

namespace GestaoOS.UI
{
    public class FormListagemOS : Form
    {
        private DataGridView dgvOS;
        private Button btnNovaOS, btnSair;
        private readonly OrdemServicoRepository _osRepo;

        public FormListagemOS()
        {
            _osRepo = new OrdemServicoRepository();
            ConfigurarComponentes();
            CarregarDados();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Consulta de Ordens de Serviço";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            dgvOS = new DataGridView 
            { 
                Dock = DockStyle.Top, 
                Height = 350, 
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            var painelAcoes = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(10) };
            
            btnNovaOS = new Button { Text = "Nova OS", Width = 120, Height = 30 };
            btnSair = new Button { Text = "Sair", Width = 100, Height = 30 };

            painelAcoes.Controls.Add(btnNovaOS);
            painelAcoes.Controls.Add(btnSair);

            this.Controls.Add(dgvOS);
            this.Controls.Add(painelAcoes);

            btnSair.Click += (s, e) => this.Close();
            btnNovaOS.Click += (s, e) => {
                using (var frm = new FormOrdemServico()) {
                    if (frm.ShowDialog() == DialogResult.OK) CarregarDados();
                }
            };
        }

        private void CarregarDados()
        {
            try
            {
                var lista = _osRepo.ListarTodas();
                // Mapeamento simples para exibição amigável na Grid
                dgvOS.DataSource = lista.Select(o => new {
                    o.Id,
                    Cliente = o.ClienteId, // Aqui o ideal seria o Nome, mas usaremos o ID para simplificar o ADO puro
                    Data = o.DataAbertura,
                    o.Status,
                    Total = o.ValorTotal.ToString("C2")
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar OS: " + ex.Message);
            }
        }
    }
}