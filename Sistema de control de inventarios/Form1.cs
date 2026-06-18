using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Windows.Forms;

namespace Sistema_de_control_de_inventarios
{
    public partial class Form1 : Form
    {
        private List<Articulo> inventario = new List<Articulo>();
        private readonly string RutaArchivo = Path.Combine(Application.StartupPath, "InventarioDatos.txt");

        public Form1()
        {
            InitializeComponent();
            // Cargar al iniciar si existe archivo
            try
            {
                CargarDesdeDisco();
            }
            catch
            {
                // ignorar errores al cargar inicial
            }
            ActualizarInventario();
            // Permitir doble clic para editar/llenar campos
            listBoxInventario.DoubleClick += ListBoxInventario_DoubleClick;
        }

        private void ActualizarInventario()
        {
            listBoxInventario.Items.Clear();
            foreach (var art in inventario)
            {
                listBoxInventario.Items.Add(art.ToString());
            }
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxID.Text)) throw new Exception("ID requerido.");
                if (string.IsNullOrWhiteSpace(textBoxNombre.Text)) throw new Exception("Nombre requerido.");

                int id = int.Parse(textBoxID.Text.Trim());
                if (inventario.Exists(a => a.ID == id)) throw new Exception("ID duplicado.");

                string nombre = textBoxNombre.Text.Trim();
                decimal costo = decimal.Parse(textBoxCostoUnitario.Text.Trim(), CultureInfo.InvariantCulture);
                int cantidad = int.Parse(textBoxCantidad.Text.Trim());
                DateTime fecha = dateTimePickerFecha.Value.Date;
                string metodo = comboBoxMetodoValuacion.SelectedItem?.ToString() ?? "PEPS";

                var articulo = new Articulo(id, nombre, costo, cantidad, fecha, metodo);
                inventario.Add(articulo);

                ActualizarInventario();
                GuardarEnDisco();

                // Limpiar campos básicos
                textBoxID.Clear();
                textBoxNombre.Clear();
                textBoxCostoUnitario.Clear();
                textBoxCantidad.Clear();
                comboBoxMetodoValuacion.SelectedIndex = 0;
            }
            catch (FormatException)
            {
                MessageBox.Show("Revise el formato de los campos numéricos (ID, costo, cantidad).", "Formato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            if (listBoxInventario.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un artículo para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var seleccionado = listBoxInventario.SelectedItem.ToString();
            // Buscar por ID al inicio de la línea (antes del primer '|' o espacio)
            var idStr = seleccionado.Split(new[] { '|', ' ' }, StringSplitOptions.RemoveEmptyEntries)[0];
            if (int.TryParse(idStr, out int id))
            {
                inventario.RemoveAll(a => a.ID == id);
                ActualizarInventario();
                GuardarEnDisco();
            }
        }

        private void buttonGuardar_Click(object sender, EventArgs e) => GuardarEnDisco();

        private void buttonCargar_Click(object sender, EventArgs e)
        {
            try
            {
                CargarDesdeDisco();
                ActualizarInventario();
                MessageBox.Show("Datos cargados correctamente.", "Cargar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuardarEnDisco()
        {
            try
            {
                using var sw = new StreamWriter(RutaArchivo, false);
                foreach (var art in inventario)
                {
                    sw.WriteLine(art.GenerarLineaArchivo());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar en disco: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDesdeDisco()
        {
            inventario.Clear();
            if (!File.Exists(RutaArchivo)) return;

            using var sr = new StreamReader(RutaArchivo);
            string linea;
            while ((linea = sr.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                try
                {
                    var art = Articulo.FromLineaArchivo(linea);
                    inventario.Add(art);
                }
                catch
                {
                    // ignorar entradas corruptas
                }
            }
        }

        private void ListBoxInventario_DoubleClick(object? sender, EventArgs e)
        {
            if (listBoxInventario.SelectedIndex < 0) return;
            var seleccionado = listBoxInventario.SelectedItem.ToString();
            var partes = seleccionado?.Split('|');
            if (partes == null || partes.Length < 1) return;

            if (int.TryParse(partes[0].Trim(), out int id))
            {
                var art = inventario.Find(a => a.ID == id);
                if (art != null)
                {
                    textBoxID.Text = art.ID.ToString();
                    textBoxNombre.Text = art.Nombre;
                    textBoxCostoUnitario.Text = art.CostoUnitario.ToString(CultureInfo.InvariantCulture);
                    textBoxCantidad.Text = art.Cantidad.ToString();
                    dateTimePickerFecha.Value = art.FechaIngreso;
                    comboBoxMetodoValuacion.SelectedItem = art.MetodoValuacion;
                }
            }
        }

        private void listBoxInventario_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxCantidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxCostoUnitario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}