using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4
{
    public partial class Form1 : Form
    {
        private Trabajador[] trabajadores;
        private int cantidad = 0;
        private int ingresados = 0;
        private int contadorTimer = 0;

        public Form1()
        {
            InitializeComponent();
            btnAgregar.Enabled = false;
            btnMostrar.Enabled = false;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCantidad.Text, out cantidad) && cantidad > 0)
            {
                trabajadores = new Trabajador[cantidad];
                btnAgregar.Enabled = true;
                btnIniciar.Enabled = false;
                lblResultados.Text = "Ingrese los datos de cada trabajador.";
            }
            else
            {
                MessageBox.Show("Ingrese una cantidad válida mayor a cero.");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string horasTexto = txtHoras.Text;
            int categoriaSeleccionada = cmbCategoria.SelectedIndex + 1;

            if (nombre == "" || horasTexto == "" || cmbCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            if (!int.TryParse(horasTexto, out int horas))
            {
                MessageBox.Show("Las horas deben ser un número entero.");
                return;
            }

            trabajadores[ingresados] = new Trabajador(nombre, horas, categoriaSeleccionada);
            ingresados++;

            txtNombre.Text = "";
            txtHoras.Text = "";
            cmbCategoria.SelectedIndex = -1;

            lblResultados.Text = $"Trabajador {ingresados} de {cantidad} ingresado.";

            if (ingresados == cantidad)
            {
                btnAgregar.Enabled = false;
                btnMostrar.Enabled = true;
                lblResultados.Text = "Todos ingresados. Presione Mostrar resultados.";
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            contadorTimer = 0;
            lblResultados.Text = "";
            timer1.Interval = 1500;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (contadorTimer < cantidad)
            {
                Trabajador t = trabajadores[contadorTimer];
                lblResultados.Text += $"Nombre: {t.Nombre}\n" +
                                      $"   Salario bruto:      ${t.CalcularSalarioBruto():N0}\n" +
                                      $"   Seguridad social:  -${t.CalcularSeguridadSocial():N0}\n" +
                                      $"   Impuesto:          -${t.CalcularImpuesto():N0}\n" +
                                      $"   Salario neto:       ${t.CalcularSalarioNeto():N0}\n" +
                                      $"--------------------------------\n";
                contadorTimer++;
            }
            else
            {
                timer1.Stop();

                double totalPagado = 0;
                double totalImpuestos = 0;
                double totalSegSocial = 0;

                foreach (Trabajador t in trabajadores)
                {
                    totalPagado += t.CalcularSalarioNeto();
                    totalImpuestos += t.CalcularImpuesto();
                    totalSegSocial += t.CalcularSeguridadSocial();
                }

                lblTotales.Text = $"Total pagado por la empresa: ${totalPagado:N0}\n" +
                                  $"Total pagado en impuestos: ${totalImpuestos:N0}\n" +
                                  $"Total seguridad social: ${totalSegSocial:N0}";
            }
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}