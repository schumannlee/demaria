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
            
            // Vinculando a abertura do formulário de clientes aqui
            var mnuClientes = new ToolStripMenuItem("Clientes", null, (s, e) => 
            {
                using (var frm = new FormClientes())
                {
                    frm.ShowDialog();
                }
            });
            
            mnuCadastros.DropDownItems.Add(mnuClientes);
            menu.Items.Add(mnuCadastros);
            this.Controls.Add(menu);
        }
    }
}