using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pry_Godoy_AppBarLaMilanga
{
    public partial class BarMilanga : Form
    {
        // 1. Arreglo bidimensional para almacenar las ventas (5 filas x 4 columnas)
        private float[,] ventas;

        // 2. Arreglos para nombres (constantes)
        private string[] mozos = { "Julio", "Esteban", "Javier", "Gonzalo", "Alberto" };
        private string[] categorias = { "Comidas", "Bebidas sin alcohol", "Bebidas con alcohol", "Postres" };

        public BarMilanga()
        {
            InitializeComponent();
            ConfigurarGrillaInicial(); // Llama a la configuración de la grilla

            // 3. Deshabilitar botones de consulta al inicio
            btnMozoDelDia.Enabled = false;
            btnTotales.Enabled = false;
        }

        /// <summary>
        /// Configura el DataGridView con los nombres de mozos y categorías.
        /// </summary>
        private void ConfigurarGrillaInicial()
        {
            // Borrar columnas automáticas por si acaso y asegurarse de no generar filas automáticas
            dgvVentas.Columns.Clear();
            dgvVentas.Rows.Clear();
            dgvVentas.AllowUserToAddRows = false; // El usuario solo carga, no agrega filas

            // Añadir las 4 columnas de categorías
            foreach (string cat in categorias)
            {
                dgvVentas.Columns.Add(cat.Replace(" ", ""), cat); // Nombre interno simple, texto legible
            }

            // Añadir las 5 filas para los mozos
            dgvVentas.Rows.Add(5);

            // Poner los nombres de los mozos en los encabezados de fila
            for (int i = 0; i < mozos.Length; i++)
            {
                dgvVentas.Rows[i].HeaderCell.Value = mozos[i];
            }

            // Ajustar el ancho del encabezado de fila para que se vea el nombre
            dgvVentas.RowHeadersWidth = 100;
        }
        private void btnValidar_Click(object sender, EventArgs e)
        {

        }
        private void btnMozoDelDia_Click(object sender, EventArgs e)
        {

        }
        private void btnTotales_Click(object sender, EventArgs e)
        {
            float[] totalPorCategoria = new float[categorias.Length];
            float granTotal = 0;

            // 1. Recorrer las columnas (categorías)
            for (int c = 0; c < categorias.Length; c++)
            {
                float sumaCategoria = 0;
                // 2. Sumar las filas (mozos) de esa categoría
                for (int f = 0; f < mozos.Length; f++)
                {
                    sumaCategoria += ventas[f, c];
                }

                // 3. Guardar el total de esa categoría
                totalPorCategoria[c] = sumaCategoria;

                // 4. Acumular al gran total
                granTotal += sumaCategoria;
            }

            // 5. Mostrar los resultados en los TextBoxes correspondientes
            // (Asumiendo que los TextBoxes de totales son en orden de Comidas, Beb. s/a, Beb. c/a, Postres, Total general)

            // Usando los nombres de tu diseñador:
            txtTotalComidas.Text = totalPorCategoria[0].ToString("C2");
            txtTotalBebSin.Text = totalPorCategoria[1].ToString("C2");
            txtTotalBebCon.Text = totalPorCategoria[2].ToString("C2");
            txtTotalPostres.Text = totalPorCategoria[3].ToString("C2");

            txtGranTotal.Text = granTotal.ToString("C2");
        }

        private void btnValidar_Click_1(object sender, EventArgs e)
        {
            // Crear/reiniciar el arreglo bidimensional
            ventas = new float[mozos.Length, categorias.Length];
            bool datosValidos = true;

            // Recorrer la grilla (DataGridView)
            for (int f = 0; f < mozos.Length; f++) // Filas (mozos: 5)
            {
                for (int c = 0; c < categorias.Length; c++) // Columnas (categorías: 4)
                {
                    object valorCelda = dgvVentas.Rows[f].Cells[c].Value;
                    float valorNumerico = 0;

                    // 1. Verificar si la celda está vacía o no es un número
                    if (valorCelda == null || !float.TryParse(valorCelda.ToString(), out valorNumerico))
                    {
                        datosValidos = false;
                        // Marcar el error
                        dgvVentas.Rows[f].Cells[c].Style.BackColor = Color.Red;
                    }
                    else
                    {
                        // 2. Es válido, guardar el valor en nuestro arreglo 2D
                        ventas[f, c] = valorNumerico;
                        // 3. Resetear el color (por si se corrigió un error anterior)
                        dgvVentas.Rows[f].Cells[c].Style.BackColor = Color.White;
                    }
                }
            }

            // Resultado final de la validación
            if (datosValidos)
            {
                MessageBox.Show("Datos validados correctamente.", "Validación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnMozoDelDia.Enabled = true; // Habilitar consultas
                btnTotales.Enabled = true;
            }
            else
            {
                MessageBox.Show("Error: Verifique las celdas marcadas. Solo se admiten valores numéricos (incluido el cero).", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnMozoDelDia.Enabled = false; // Deshabilitar consultas
                btnTotales.Enabled = false;
            }
        }

        private void btnMozoDelDia_Click_1(object sender, EventArgs e)
        {
            float maxVenta = -1;
            int indiceMozoMax = -1;

            // Recorrer las filas (mozos)
            for (int f = 0; f < mozos.Length; f++)
            {
                float totalMozo = 0;

                // Sumar las ventas del mozo en todas las categorías
                for (int c = 0; c < categorias.Length; c++)
                {
                    totalMozo += ventas[f, c];
                }

                // Comparar y actualizar el máximo
                if (totalMozo > maxVenta)
                {
                    maxVenta = totalMozo;
                    indiceMozoMax = f;
                }
            }

            // Mostrar resultados en los TextBoxes
            txtMozoNombre.Text = mozos[indiceMozoMax];
            txtMozoTotal.Text = maxVenta.ToString("C2"); // "C2" para formato moneda con 2 decimales
        }
    }
}






