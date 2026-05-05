using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Services;
using GestaoOS.Repositories;
using System.Linq;
using System.ComponentModel;

namespace GestaoOS.UI
{
    public class FormOrdemServico : Form
    {
        private ComboBox cbClientes;
        private DataGridView dgvItens;
        private Label lblTotal;
        private Button btnSalvar, btnAdicionarItem, btnRemoverItem;
        
        private readonly OrdemServicoService _osService;
        private readonly ClienteRepository _clienteRepo;
        private BindingList<OrdemServicoItem> _itensLista;
        private OrdemServico _os;

        public FormOrdemServico()
        {
            var clienteRepo = new ClienteRepository();
            var osRepo = new OrdemServicoRepository();
            _osService = new OrdemServicoService(osRepo, clienteRepo);
            _clienteRepo = clienteRepo;
            
            _os = new OrdemServico { Status = "Aberta", DataAbertura = DateTime.Now, Itens = new List<OrdemServicoItem>() };
            _itensLista = new BindingList<OrdemServicoItem>(_os.Itens);
            
            ConfigurarComponentes();
            CarregarClientes();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Lançamento de Ordem de Serviço";
            this.Size = new Size(850, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblCli = new Label { Text = "Cliente:", Left = 20, Top = 20, Width = 50 };
            cbClientes = new ComboBox { Left = 80, Top = 20, Width = 350, DropDownStyle = ComboBoxStyle.DropDownList };

            dgvItens = new DataGridView { 
                Left = 20, Top = 60, Width = 790, Height = 250,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvItens.DataSource = _itensLista;

            btnAdicionarItem = new Button { Text = "+ Adicionar Serviço", Left = 20, Top = 320, Width = 150 };
            btnRemoverItem = new Button { Text = "- Remover Item", Left = 180, Top = 320, Width = 150 };
            
            lblTotal = new Label { 
                Text = "Total: R$ 0,00", Left = 640, Top = 320, Width = 170, 
                Font = new Font(this.Font, FontStyle.Bold), TextAlign = ContentAlignment.TopRight 
            };

            btnSalvar = new Button { Text = "Finalizar OS", Left = 710, Top = 410, Width = 100, Height = 30 };

            this.Controls.AddRange(new Control[] { lblCli, cbClientes, dgvItens, btnAdicionarItem, btnRemoverItem, lblTotal, btnSalvar });

            btnAdicionarItem.Click += BtnAdicionarItem_Click;
            btnRemoverItem.Click += BtnRemoverItem_Click;
            btnSalvar.Click += BtnSalvar_Click;
        }

        private void CarregarClientes()
        {
            cbClientes.DataSource = _clienteRepo.ListarTodos().Where(c => c.Ativo).ToList();
            cbClientes.DisplayMember = "Nome";
            cbClientes.ValueMember = "Id";
            cbClientes.SelectedIndex = -1;
        }

        private void BtnAdicionarItem_Click(object sender, EventArgs e)
        {
            using (var frmBusca = new FormBuscaServico())
            {
                if (frmBusca.ShowDialog() == DialogResult.OK)
                {
                    var servico = frmBusca.ServicoSelecionado;
                    var novoItem = new OrdemServicoItem
                    {
                        ServicoId = servico.Id,
                        Quantidade = 1,
                        ValorUnitario = servico.ValorBase,
                        ValorTotal = servico.ValorBase
                    };
                    
                    _itensLista.Add(novoItem);
                    AtualizarTotal();
                }
            }
        }

        private void BtnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dgvItens.SelectedRows.Count > 0)
            {
                var item = (OrdemServicoItem)dgvItens.SelectedRows[0].DataBoundItem;
                _itensLista.Remove(item);
                AtualizarTotal();
            }
        }

        private void AtualizarTotal()
        {
            _os.ValorTotal = _itensLista.Sum(i => i.ValorTotal);
            lblTotal.Text = $"Total: {_os.ValorTotal:C2}";
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbClientes.SelectedValue == null) throw new Exception("Selecione um cliente.");
                if (_itensLista.Count == 0) throw new Exception("Adicione ao menos um serviço.");
                
                _os.ClienteId = (int)cbClientes.SelectedValue;
                _osService.ProcessarESalvar(_os, "USUARIO_LOGADO");
                
                MessageBox.Show("Ordem de Serviço gravada com sucesso!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}