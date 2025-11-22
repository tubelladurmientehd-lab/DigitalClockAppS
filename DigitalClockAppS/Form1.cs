using System;
using System.Drawing;
using System.Windows.Forms;

namespace DigitalClockApp
{
    public class Form1 : Form
    {
        private Label lblTime;
        private Label lblDate;
        private System.Windows.Forms.Timer timer;

        public Form1()
        {
            BuildUI();
            StartClock();
        }

        private void BuildUI()
        {
            // 1. Configuración de la Ventana (Estilo Night Mode)
            Text = "Reloj Digital";
            Size = new Size(450, 250);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(30, 30, 30); // Gris oscuro suave
            FormBorderStyle = FormBorderStyle.FixedDialog; // Borde fijo limpio
            MaximizeBox = false; // No necesitamos maximizar un reloj pequeño

            // 2. Etiqueta Hora (Fuente Monoespaciada)
            lblTime = new Label
            {
                // 'Consolas' evita que el texto tiemble cuando cambian los números
                Font = new Font("Consolas", 42, FontStyle.Bold),
                AutoSize = true,
                ForeColor = Color.SpringGreen, // Verde moderno tipo LED
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 3. Etiqueta Fecha
            lblDate = new Label
            {
                Font = new Font("Segoe UI", 14),
                AutoSize = true,
                ForeColor = Color.Silver, // Gris claro para contraste
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Añadir controles
            Controls.Add(lblTime);
            Controls.Add(lblDate);
        }

        private void StartClock()
        {
            // Intervalo 100ms para mayor precisión visual al cambiar el segundo
            timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += (s, e) => UpdateClock();
            timer.Start();

            UpdateClock(); // Primera actualización inmediata
        }

        private void UpdateClock()
        {
            DateTime now = DateTime.Now;

            lblTime.Text = now.ToString("HH:mm:ss");
            lblDate.Text = now.ToString("dddd, dd MMMM yyyy");

            // Centrar dinámicamente (Calculado en cada tick por si cambia el ancho del texto)
            CenterControl(lblTime, 40); // 40px desde arriba
            CenterControl(lblDate, 120); // 120px desde arriba
        }

        // Helper para centrar controles fácilmente
        private void CenterControl(Control ctrl, int topPosition)
        {
            ctrl.Top = topPosition;
            ctrl.Left = (this.ClientSize.Width - ctrl.Width) / 2;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer?.Stop();
            timer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}