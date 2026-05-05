using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestaoOS.UI
{
    public class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            this.Text = "Sistema de Gestão de OS - DeMaria";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            var menu = new MenuStrip();
            var mnuCadastros = new ToolStripMenuItem("Cadastros");
            var mnuClientes = new ToolStripMenuItem("Clientes", null, (s, e) => MessageBox.Show("Em breve: Tela de Clientes"));
            var mnuServicos = new ToolStripMenuItem("Serviços", null, (s, e) => MessageBox.Show("Em breve: Tela de Serviços"));
            
            var mnuOperacoes = new ToolStripMenuItem("Operações");
            var mnuOS = new ToolStripMenuItem("Ordens de Serviço", null, (s, e) => MessageBox.Show("Em breve: Tela de OS"));

            mnuCadastros.DropDownItems.Add(mnuClientes);
            mnuCadastros.DropDownItems.Add(mnuServicos);
            mnuOperacoes.DropDownItems.Add(mnuOS);
            menu.Items.Add(mnuCadastros);
            menu.Items.Add(mnuOperacoes);

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);
        }
    }
}