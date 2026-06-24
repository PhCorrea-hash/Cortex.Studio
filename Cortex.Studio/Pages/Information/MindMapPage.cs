using Cortex.Studio.Components;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Cortex.Studio.Pages
{
    public class MindMapPage : UserControl, ICxPage
    {
        public string PageTitle => "Mapas Mentais";
        public string PageDescription => "Crie conexões e estruture tarefas livremente pelo canvas.";

        private MindMapCanvas _canvas = default!;

        public MindMapPage()
        {
            BackColor = CxTheme.Background;
            Dock = DockStyle.Fill;
            BuildPage();
        }

        private void BuildPage()
        {
            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = CxTheme.Surface,
                Padding = new Padding(18, 15, 18, 15)
            };

            Button addNodeBtn = new Button
            {
                Text = "+ Adicionar Card",
                Width = 140,
                Dock = DockStyle.Left,
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            addNodeBtn.FlatAppearance.BorderSize = 0;
            addNodeBtn.Click += (_, _) => _canvas.AddNode("Novo Card", new Point(50, 50));

            topBar.Controls.Add(addNodeBtn);

            _canvas = new MindMapCanvas
            {
                Dock = DockStyle.Fill,
                BackColor = CxTheme.Background
            };

            Controls.Add(_canvas);
            Controls.Add(topBar);
        }
    }

    // O Canvas Customizado
    public class MindMapCanvas : Panel
    {
        public List<MindMapNode> Nodes { get; private set; } = new();

        public MindMapCanvas()
        {
            DoubleBuffered = true; // Essencial para evitar flickering ao arrastar
            AllowDrop = true;
        }

        public void AddNode(string text, Point location)
        {
            var node = new MindMapNode(text)
            {
                Location = location
            };

            // Força o canvas a redesenhar as linhas quando um card se move
            node.NodeMoved += (_, _) => Invalidate();

            Nodes.Add(node);
            Controls.Add(node);
            node.BringToFront();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Nodes.Count < 2) return;

            // Desenha uma linha básica conectando os cards sequencialmente (apenas para demonstração)
            // Em uma implementação avançada, você teria uma lista de conexões (Nó A -> Nó B)
            using Pen connectionPen = new Pen(CxTheme.Primary, 2);
            for (int i = 0; i < Nodes.Count - 1; i++)
            {
                Point p1 = GetCenter(Nodes[i]);
                Point p2 = GetCenter(Nodes[i + 1]);
                e.Graphics.DrawLine(connectionPen, p1, p2);
            }
        }

        private Point GetCenter(Control c)
        {
            return new Point(c.Location.X + (c.Width / 2), c.Location.Y + (c.Height / 2));
        }
    }

    // O Controle do Card
    public class MindMapNode : Panel
    {
        private bool _isDragging = false;
        private Point _dragStartPoint;

        public event EventHandler? NodeMoved;

        public MindMapNode(string text)
        {
            Size = new Size(160, 80);
            BackColor = CxTheme.SurfaceLight;
            BorderStyle = BorderStyle.FixedSingle;
            Cursor = Cursors.SizeAll;

            TextBox content = new TextBox
            {
                Text = text,
                Multiline = true,
                Dock = DockStyle.Fill,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.None,
                Font = CxFonts.Text(9),
                Margin = new Padding(5)
            };

            // Repassa os eventos do TextBox para o painel pai para permitir o arraste
            content.MouseDown += Node_MouseDown;
            content.MouseMove += Node_MouseMove;
            content.MouseUp += Node_MouseUp;

            Controls.Add(content);

            MouseDown += Node_MouseDown;
            MouseMove += Node_MouseMove;
            MouseUp += Node_MouseUp;
        }

        private void Node_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                _dragStartPoint = e.Location;
                BringToFront();
            }
        }

        private void Node_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                // Calcula a nova posição
                Control parent = Parent;
                if (parent != null)
                {
                    Point newLocation = new Point(
                        Left + e.X - _dragStartPoint.X,
                        Top + e.Y - _dragStartPoint.Y
                    );
                    Location = newLocation;
                    NodeMoved?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void Node_MouseUp(object? sender, MouseEventArgs e)
        {
            _isDragging = false;
        }
    }
}