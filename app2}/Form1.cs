using System;
using System.Drawing;
using System.Windows.Forms;

namespace ModernForm
{
    public partial class Form1 : Form
    {
        private Timer fadeInTimer;
        private TextBox txtNombre;
        private Button btnEnviar;
        private Label lblTitulo;
        private Panel card;

        public Form1()
        {
            InitializeComponent(); // necesario para el diseñador
            this.Opacity = 0;
            CrearInterfaz();
            IniciarAnimacion();
        }

        private void CrearInterfaz()
        {
            // Formulario
            this.Text = "Formulario - Full Stack Style";
            this.BackColor = ColorTranslator.FromHtml("#2C3E50");
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Tarjeta central
            card = new Panel();
            card.BackColor = ColorTranslator.FromHtml("#34495E");
            card.Size = new Size(350, 220);
            card.Location = new Point((this.ClientSize.Width - card.Width) / 2,
                                      (this.ClientSize.Height - card.Height) / 2);
            card.Anchor = AnchorStyles.None;
            this.Controls.Add(card);

            // Título
            lblTitulo = new Label();
            lblTitulo.Text = "Ingrese su nombre";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point((card.Width - lblTitulo.Width) / 2, 20);
            card.Controls.Add(lblTitulo);

            // Input
            txtNombre = new TextBox();
            txtNombre.Font = new Font("Segoe UI", 12);
            txtNombre.Width = 250;
            txtNombre.Location = new Point((card.Width - txtNombre.Width) / 2, 80);
            card.Controls.Add(txtNombre);

            // Botón
            btnEnviar = new Button();
            btnEnviar.Text = "Enviar";
            btnEnviar.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnEnviar.BackColor = ColorTranslator.FromHtml("#1ABC9C");
            btnEnviar.ForeColor = Color.White;
            btnEnviar.FlatStyle = FlatStyle.Flat;
            btnEnviar.FlatAppearance.BorderSize = 0;
            btnEnviar.Size = new Size(120, 40);
            btnEnviar.Location = new Point((card.Width - btnEnviar.Width) / 2, 140);
            btnEnviar.Cursor = Cursors.Hand;
            btnEnviar.Click += BtnEnviar_Click;

            // Hover efecto
            btnEnviar.MouseEnter += (s, e) => { btnEnviar.BackColor = ColorTranslator.FromHtml("#16A085"); };
            btnEnviar.MouseLeave += (s, e) => { btnEnviar.BackColor = ColorTranslator.FromHtml("#1ABC9C"); };

            card.Controls.Add(btnEnviar);
        }

        private void BtnEnviar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Por favor, ingresa tu nombre.", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show($"Hola, {nombre}! 🎉", "Bienvenido",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void IniciarAnimacion()
        {
            fadeInTimer = new Timer();
            fadeInTimer.Interval = 30; // velocidad
            fadeInTimer.Tick += (s, e) =>
            {
                if (this.Opacity < 1)
                {
                    this.Opacity += 0.05;
                }
                else
                {
                    fadeInTimer.Stop();
                }
            };
            fadeInTimer.Start();
        }
    }
}

