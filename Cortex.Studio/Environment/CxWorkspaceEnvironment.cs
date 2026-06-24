using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Environment
{
    public static class CxWorkspaceEnvironment
    {
        // Variáveis de Estado
        public static float ScaleFactor { get; private set; } = 1.0f;
        public static int WindowWidth { get; private set; }
        public static int WindowHeight { get; private set; }
        public static int AvailableContentWidth { get; private set; }

        // Configurações Fixas do seu Design System
        public static readonly int SidebarWidth = 290;
        public static readonly int DefaultPadding = 24;

        // O "Observable": Evento que avisa o sistema que a tela mudou de tamanho
        public static event EventHandler? WorkspaceResized;

        /// <summary>
        /// Injeta o formulário principal do sistema para que o motor possa rastreá-lo.
        /// </summary>
        public static void Initialize(Form mainForm)
        {
            UpdateMetrics(mainForm);

            // Sempre que o usuário maximizar, minimizar ou arrastar a borda da janela...
            mainForm.Resize += (s, e) =>
            {
                UpdateMetrics(mainForm);
                // Dispara o evento para todos os componentes que estiverem escutando
                WorkspaceResized?.Invoke(null, EventArgs.Empty);
            };
        }

        private static void UpdateMetrics(Form mainForm)
        {
            // 1. Calcula o fator de escala real do Windows (ex: 125%, 150%)
            using (Graphics g = mainForm.CreateGraphics())
            {
                ScaleFactor = g.DpiX / 96f;
            }

            // 2. Lê a área interna real do formulário (ignorando as bordas do Windows)
            WindowWidth = mainForm.ClientSize.Width;
            WindowHeight = mainForm.ClientSize.Height;

            // 3. O "Pulo do Gato": Calcula quanto espaço sobra para a página em si
            // Desconta a barra lateral e os paddings da esquerda e direita
            AvailableContentWidth = WindowWidth - SidebarWidth - (DefaultPadding * 2);
        }

        /// <summary>
        /// Utilitário matemático para os grids saberem quantos cards cabem na linha atual
        /// </summary>
        public static int CalculateColumnsForCards(int baseCardWidth, int spacing)
        {
            // Pega o card + a margem direita dele
            int totalWidthPerCard = (int)(baseCardWidth * ScaleFactor) + spacing;

            // Quantas vezes isso cabe na tela que sobrou?
            int columns = AvailableContentWidth / totalWidthPerCard;

            return Math.Max(1, columns); // Garante que no mínimo 1 card apareça
        }
    }
}
