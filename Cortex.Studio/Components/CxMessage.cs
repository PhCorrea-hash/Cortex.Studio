using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cortex.Studio.Components
{
    public static class CxMessage
    {
        /// <summary>
        /// Exibe uma notificação Toast global na tela.
        /// </summary>
        public static void Show(string message, CxMessageType type = CxMessageType.Info)
        {
            // Garante que a notificação será criada na thread principal da UI, 
            // evitando crash caso seja chamada de métodos assíncronos (Task)
            if (Application.OpenForms.Count > 0 && Application.OpenForms[0].InvokeRequired)
            {
                Application.OpenForms[0].Invoke(new Action(() => Show(message, type)));
                return;
            }

            var toast = new CxToastForm(message, type);
            toast.Show();
        }
    }

    /// <summary>
    /// O Form invisível que atua como a notificação flutuante.
    /// </summary>
    internal class CxToastForm : Form
    {
        private System.Windows.Forms.Timer _timer;
        private int _lifeTime = 0;
        private const int MaxLifeTime = 150; // Tempo que a mensagem fica parada (ticks)
        private double _opacityStep = 0.05;

        public CxToastForm(string message, CxMessageType type)
        {
            this.FormBorderStyle = FormBorderStyle.None;

            // O SEGREDO ESTÁ AQUI: Diz ao Windows para não se meter na posição
            this.StartPosition = FormStartPosition.Manual;

            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.Size = new Size(350, 60);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Opacity = 0;

            ConfigurarLayout(message, type);
            PosicionarNaTela();

            // Configura a animação
            _timer = new System.Windows.Forms.Timer { Interval = 20 };
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void ConfigurarLayout(string message, CxMessageType type)
        {
            Color accentColor;
            string icon;

            // Define as cores e ícones baseados no tipo
            switch (type)
            {
                case CxMessageType.Success:
                    accentColor = Color.FromArgb(46, 204, 113); // Verde
                    icon = "✓";
                    break;
                case CxMessageType.Error:
                    accentColor = Color.FromArgb(231, 76, 60); // Vermelho
                    icon = "✕";
                    break;
                case CxMessageType.Warning:
                    accentColor = Color.FromArgb(241, 196, 15); // Amarelo
                    icon = "!";
                    break;
                default:
                    accentColor = Color.FromArgb(90, 50, 200); // Roxo do seu tema
                    icon = "i";
                    break;
            }

            // Barra lateral colorida para indicar o tipo visualmente
            Panel pnlBorder = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = accentColor
            };

            // Ícone (Pode ser substituído por uma PictureBox/SVG se tiver no projeto)
            Label lblIcon = new Label
            {
                Text = icon,
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(15, (this.Height - 30) / 2),
                AutoSize = true
            };

            // Texto da mensagem
            Label lblMessage = new Label
            {
                Text = message,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(45, (this.Height - 20) / 2),
                AutoSize = true,
                MaximumSize = new Size(290, 0) // Quebra linha se o texto for muito grande
            };

            // Centraliza o texto verticalmente se houver quebra de linha
            lblMessage.Top = (this.Height - lblMessage.Height) / 2;

            this.Controls.Add(pnlBorder);
            this.Controls.Add(lblIcon);
            this.Controls.Add(lblMessage);

            // Permite clicar na mensagem para fechá-la na hora
            this.Click += (s, e) => FecharNotificacao();
            lblMessage.Click += (s, e) => FecharNotificacao();
        }

        private void PosicionarNaTela()
        {
            // Pega a área útil do monitor principal (ignorando a barra de tarefas do Windows)
            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;

            // Lógica de empilhamento: Verifica se já existem outras mensagens abertas
            int openToastsCount = 0;
            foreach (Form form in Application.OpenForms)
            {
                if (form is CxToastForm) openToastsCount++;
            }

            // Posiciona no canto inferior direito, empilhando para cima
            int x = workingArea.Right - this.Width - 20;
            int y = workingArea.Bottom - (this.Height * openToastsCount) - (10 * openToastsCount) - 20;

            this.Location = new Point(x, y);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_lifeTime < MaxLifeTime)
            {
                // Fade-In
                if (this.Opacity < 1.0)
                    this.Opacity += _opacityStep;

                _lifeTime++;
            }
            else
            {
                // Fade-Out
                if (this.Opacity > 0)
                {
                    this.Opacity -= _opacityStep;
                }
                else
                {
                    FecharNotificacao();
                }
            }
        }

        private void FecharNotificacao()
        {
            _timer.Stop();
            _timer.Dispose();
            this.Close();
            this.Dispose();
        }
    }
}
