using System;
using System.Windows.Forms;
using GestaoOS.Entities;
using GestaoOS.Services;

namespace GestaoOS.UI
{
    public class FormCadastroServico : Form
    {
        private readonly ServicoService _service;
        private readonly Servico? _servicoExistente;

        private TextBox txtDescricao = null!;
        private NumericUpDown numValor = null!;
        private NumericUpDown numImposto = null!;
        private Button btnSalvar = null!;

        public FormCadastroServico(ServicoService service, Servico? servico = null)
        {
            _service = service;
            _servicoExistente = servico;
            ConfigurarComponentes();
            if (_servicoExistente != null) PreencherDados();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Cadastro de Serviço";
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;

            var lblDesc = new Label { Text = "Descrição:", Left = 20, Top = 20, AutoSize = true };
            txtDescricao = new TextBox { Left = 20, Top = 40, Width = 340 };

            var lblVal = new Label { Text = "Valor Base (R$):", Left = 20, Top = 80, AutoSize = true };
            numValor = new NumericUpDown { Left = 20, Top = 100, Width = 150, DecimalPlaces = 2, Maximum = 100000 };

            var lblImp = new Label { Text = "Imposto (%):", Left = 210, Top = 80, AutoSize = true };
            numImposto = new NumericUpDown { Left = 210, Top = 100, Width = 150, DecimalPlaces = 2, Maximum = 100 };

            btnSalvar = new Button { Text = "Salvar", Left = 260, Top = 180, Width = 100, Height = 35 };
            btnSalvar.Click += BtnSalvar_Click;

            this.Controls.AddRange(new Control[] { lblDesc, txtDescricao, lblVal, numValor, lblImp, numImposto, btnSalvar });
        }

        private void PreencherDados()
        {
            txtDescricao.Text = _servicoExistente!.Descricao;
            numValor.Value = _servicoExistente.ValorBase;
            numImposto.Value = _servicoExistente.PercentualImposto;
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            try
            {
                var s = _servicoExistente ?? new Servico();
                s.Descricao = txtDescricao.Text;
                s.ValorBase = numValor.Value;
                s.PercentualImposto = numImposto.Value;

                _service.Salvar(s);
                MessageBox.Show("Serviço salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}