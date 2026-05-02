using System;
using System.Drawing;
using System.Windows.Forms;
using Gestrocontraseñas.core; // Referencia a tu clase PasswordManager

namespace Gestrocontraseñas
{
    public partial class Form1 : Form
    {
        // Controles definidos manualmente
        private GroupBox grupoConfig;
        private NumericUpDown numLargo; // Usamos este en vez de TextBox para validar números automáticamente
        private Button btnEjecutar;
        private TextBox txtDisplay;
        private Label lblCalidad;

        public Form1()
        {
            InitializeComponent();
            ConfigurarEscena();
        }

        private void ConfigurarEscena()
        {
            // Apariencia del Formulario principal
            this.Text = "Panel de Seguridad";
            this.Size = new Size(450, 350);
            this.Padding = new Padding(15);
            this.Font = new Font("Segoe UI", 9);

            // Contenedor Grupal
            grupoConfig = new GroupBox
            {
                Text = " Configuración de Generación ",
                Dock = DockStyle.Top,
                Height = 100,
                Padding = new Padding(10)
            };

            Label lblInfo = new Label { Text = "Longitud:", Location = new Point(15, 35), AutoSize = true };

            // Reemplazamos el TextBox por un NumericUpDown (más profesional para números)
            numLargo = new NumericUpDown
            {
                Location = new Point(80, 32),
                Width = 60,
                Minimum = 1,
                Maximum = 50,
                Value = 8 // Valor por defecto
            };

            btnEjecutar = new Button
            {
                Text = "GENERAR",
                Location = new Point(160, 28),
                Size = new Size(120, 30),
                BackColor = Color.LightSteelBlue,
                FlatStyle = FlatStyle.Popup
            };
            btnEjecutar.Click += ProcesarGeneracion;

            grupoConfig.Controls.Add(lblInfo);
            grupoConfig.Controls.Add(numLargo);
            grupoConfig.Controls.Add(btnEjecutar);

            // Caja de texto para mostrar el resultado (Solo lectura)
            txtDisplay = new TextBox
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Multiline = true,
                ReadOnly = true,
                TextAlign = HorizontalAlignment.Center,
                Font = new Font("Consolas", 14, FontStyle.Bold),
                BackColor = Color.WhiteSmoke
            };

            // Etiqueta de fortaleza
            lblCalidad = new Label
            {
                Text = "Esperando acción...",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11, FontStyle.Italic)
            };

            // Ensamblaje en el Formulario
            this.Controls.Add(lblCalidad);
            this.Controls.Add(grupoConfig);
            this.Controls.Add(txtDisplay);
        }

        private void ProcesarGeneracion(object sender, EventArgs e)
        {
            // Creamos la instancia usando el valor del NumericUpDown
            int longitudElegida = (int)numLargo.Value;
            PasswordManager gestor = new PasswordManager(longitudElegida);

            // Mostramos la contraseña
            txtDisplay.Text = gestor.Contraseña;

            // Lógica visual de fortaleza
            if (gestor.EsFuerte())
            {
                lblCalidad.Text = "Nivel de Seguridad: EXCELENTE";
                lblCalidad.ForeColor = Color.DarkGreen;
                txtDisplay.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblCalidad.Text = "Nivel de Seguridad: VULNERABLE";
                lblCalidad.ForeColor = Color.Firebrick;
                txtDisplay.ForeColor = Color.Black;
            }
        }
    }
}