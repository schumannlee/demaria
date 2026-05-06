using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Services;

namespace GestaoOS.UI
{
    public class FormGerarOS : Form
    {
        private readonly OrdemServicoService _osService;
        private readonly ClienteService _clienteService;
        private readonly ServicoService _servicoService;
        private OrdemServico _os;

        private ComboBox cbClientes = null!;
        private ComboBox cbServicos = null!;
        private NumericUpDown numQuantidade = null!;
        private DataGridView dgvItens = null!;
        private Label lblTotal = null!;
        private Button btnAdicionar = null!;
        private Button btnSalvar = null!;

        public FormGerarOS(OrdemServicoService osService, ClienteService clienteService, ServicoService servicoService, OrdemServico? os = null)
        {
            _osService = osService;
            _clienteService = clienteService;
            _servicoService = servicoService;
            
            // Se for nulo, nova OS. Status em maiúsculo para manter padrão do DB.
            _os = os ?? new OrdemServico { 
                DataAbertura = DateTime.Now, 
                Status = "ABERTA", 
                Itens = new List<OrdemServicoItem>() 
            };

            ConfigurarComponentes();
            CarregarDadosIniciais();
            
            if (os != null) PreencherDadosEdicao();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Gerenciamento de Ordem de Serviço";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblCli = new Label { Text = "Cliente:", Left = 20, Top = 20, AutoSize = true };
            cbClientes = new ComboBox { Left = 100, Top = 17, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            var groupItens = new GroupBox { Text = "Adicionar Serviços", Left = 20, Top = 60, Width = 740, Height = 80 };
            var lblServ = new Label { Text = "Serviço:", Left = 10, Top = 30, AutoSize = true };
            cbServicos = new ComboBox { Left = 70, Top = 27, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblQtd = new Label { Text = "Qtd:", Left = 390, Top = 30, AutoSize = true };
            numQuantidade = new NumericUpDown { Left = 430, Top = 27, Width = 60, Minimum = 1, Value = 1 };

            btnAdicionar = new Button { Text = "Adicionar", Left = 510, Top = 25, Width = 100 };
            btnAdicionar.Click += BtnAdicionar_Click;

            groupItens.Controls.AddRange(new Control[] { lblServ, cbServicos, lblQtd, numQuantidade, btnAdicionar });

            dgvItens = new DataGridView
            {
                Left = 20, Top = 150, Width = 740, Height = 300,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            lblTotal = new Label { 
                Text = "TOTAL: R$ 0,00", 
                Left = 550, Top = 470, Width = 200, 
                Font = new System.Drawing.Font(this.Font, System.Drawing.FontStyle.Bold), 
                TextAlign = System.Drawing.ContentAlignment.MiddleRight 
            };
            
            btnSalvar = new Button { Text = "Gravar OS", Left = 580, Top = 510, Width = 180, Height = 35 };
            btnSalvar.Click += BtnSalvar_Click;

            this.Controls.AddRange(new Control[] { lblCli, cbClientes, groupItens, dgvItens, lblTotal, btnSalvar });
        }

        private void CarregarDadosIniciais()
        {
            cbClientes.DataSource = _clienteService.ListarAtivos().ToList();
            cbClientes.DisplayMember = "Nome";
            cbClientes.ValueMember = "Id";

            cbServicos.DataSource = _servicoService.ListarAtivos().ToList();
            cbServicos.DisplayMember = "Descricao";
            cbServicos.ValueMember = "Id";
        }

        private void PreencherDadosEdicao()
        {
            cbClientes.SelectedValue = _os.ClienteId;
            cbClientes.Enabled = false; // Não permite trocar cliente de OS existente
            AtualizarGrid();
        }

        private void BtnAdicionar_Click(object? sender, EventArgs e)
        {
            var servico = cbServicos.SelectedItem as Servico;
            if (servico == null) return;

            // Criamos o item com os dados base. 
            // O cálculo final (impostos e totais) será feito pelo Service antes de salvar.
            var novoItem = new OrdemServicoItem
            {
                ServicoId = servico.Id,
                DescricaoServico = servico.Descricao,
                Quantidade = (int)numQuantidade.Value,
                ValorUnitario = servico.ValorBase
            };

            _os.Itens.Add(novoItem);
            AtualizarGrid();
        }

        private void AtualizarGrid()
        {
            // Forçamos o cálculo financeiro para visualização prévia na UI
            // Simulamos o que o service fará para o usuário ver o total com impostos
            decimal totalFake = 0;
            foreach(var item in _os.Itens)
            {
                var s = _servicoService.ObterPorId(item.ServicoId);
                decimal imp = s?.PercentualImposto ?? 0;
                decimal sub = item.Quantidade * item.ValorUnitario;
                item.ValorTotalItem = sub + (sub * (imp / 100));
                totalFake += item.ValorTotalItem;
            }

            dgvItens.DataSource = null;
            dgvItens.DataSource = _os.Itens.ToList();
            lblTotal.Text = $"TOTAL: {totalFake:C2}";
            
            if (dgvItens.Columns.Count > 0)
            {
                string[] ocultar = { "OrdemServicoId", "Id", "PercentualImpostoAplicado" };
                foreach (var col in ocultar)
                    if (dgvItens.Columns[col] != null) dgvItens.Columns[col].Visible = false;
            }
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!_os.Itens.Any())
                {
                    MessageBox.Show("Adicione pelo menos um serviço.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _os.ClienteId = (int)(cbClientes.SelectedValue ?? 0);
                
                // O Service cuidará da transação, auditoria e concorrência otimista
                _osService.Salvar(_os);
                
                MessageBox.Show("Operação realizada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao processar: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}