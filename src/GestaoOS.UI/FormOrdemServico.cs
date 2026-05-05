using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Services;
using GestaoOS.Repositories;
using System.Linq;

namespace GestaoOS.UI
{
    public class FormOrdemServico : Form
    {
        private ComboBox cbClientes;
        private DataGridView dgvItens;
        private Label lblTotal;
        private Button btnSalvar, btnAdicionarItem;
        
        private readonly OrdemServicoService _osService;
        private readonly ClienteRepository _clienteRepo;
        private readonly ServicoRepository _servicoRepo;
        
        private OrdemServico _os;

        public FormOrdemServico()
        {
            // Inicialização das dependências
            var clienteRepo = new ClienteRepository();
            var osRepo = new OrdemServicoRepository();
            _osService = new OrdemServicoService(osRepo, clienteRepo);
            _clienteRepo = clienteRepo;
            _servicoRepo = new ServicoRepository();
            
            _os = new OrdemServico { Status = "Aberta", Itens = new List<OrdemServicoItem>() };
            
            ConfigurarComponentes();
            CarregarClientes();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Lançamento de Ordem de Serviço";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            // Cabeçalho: Seleção de Cliente
            var lblCli = new Label { Text = "Cliente:", Left = 20, Top = 20, Width = 50 };
            cbClientes = new ComboBox { Left = 80, Top = 20, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            // Grade de Itens
            dgvItens = new DataGridView { 
                Left = 20, Top = 60, Width = 740, Height = 250,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            btnAdicionarItem = new Button { Text = "Adicionar Serviço", Left = 20, Top = 320, Width = 150 };
            lblTotal = new Label { Text = "Total: R$ 0,00", Left = 600, Top = 320, Width = 150, Font = new Font(this.Font, FontStyle.Bold) };

            btnSalvar = new Button { Text = "Finalizar OS", Left = 660, Top = 410, Width = 100, Height = 30 };

            this.Controls.AddRange(new Control[] { lblCli, cbClientes, dgvItens, btnAdicionarItem, lblTotal, btnSalvar });

            btnAdicionarItem.Click += (s, e) => MessageBox.Show("Aqui abriria uma busca de serviços.");
            btnSalvar.Click += BtnSalvar_Click;
        }

        private void CarregarClientes()
        {
            cbClientes.DataSource = _clienteRepo.ListarTodos().Where(c => c.Ativo).ToList();
            cbClientes.DisplayMember = "Nome";
            cbClientes.ValueMember = "Id";
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbClientes.SelectedValue == null) throw new Exception("Selecione um cliente.");
                
                _os.ClienteId = (int)cbClientes.SelectedValue;
                _osService.ProcessarESalvar(_os, "SISTEMA"); // "SISTEMA" simula o usuário logado
                
                MessageBox.Show("OS salva com sucesso!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}