using System;
using System.Windows.Forms;
using GestaoOS.Repositories;
using GestaoOS.Services;

namespace GestaoOS.UI
{
    static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Configurações padrão do Windows Forms para .NET 8
            ApplicationConfiguration.Initialize();

            try
            {
                // 1. Instanciação dos Repositórios
                var clienteRepo = new ClienteRepository();
                var servicoRepo = new ServicoRepository();
                var osRepo = new OrdemServicoRepository();

                // 2. Instanciação dos Serviços (Injeção de Dependência Manual)
                var clienteService = new ClienteService(clienteRepo);
                var servicoService = new ServicoService(servicoRepo);
                var osService = new OrdemServicoService(osRepo, clienteRepo);

                // 3. Inicia o formulário principal passando os serviços necessários
                // O FormPrincipal deve estar preparado para receber esses parâmetros no construtor
                Application.Run(new FormPrincipal(clienteService, servicoService, osService));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro fatal ao iniciar a aplicação: {ex.Message}\n\nDetalhes: {ex.InnerException?.Message}", 
                                "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}