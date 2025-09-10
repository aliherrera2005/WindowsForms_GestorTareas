using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GestorTareas
{
    public partial class Form1 : Form
    {
        // Lista en memoria
        private readonly List<Tarea> listaTareas = new List<Tarea>();

        public Form1()
        {
            InitializeComponent();
            // Opcional: dejar seleccionado un estado por defecto
            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;
        }

        // Refresca el DataGridView con la lista actualizada
        private void ActualizarGrid()
        {
            dgvTareas.DataSource = null;
            dgvTareas.DataSource = listaTareas;
        }

        // AGREGAR TAREA
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nuevoCodigo = txtCodigo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nuevoCodigo) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar al menos Código y Nombre.");
                return;
            }

            // Verificar si ya existe una tarea con el mismo código
            bool codigoExistente = listaTareas.Exists(t =>
                string.Equals(t.Codigo, nuevoCodigo, StringComparison.OrdinalIgnoreCase));

            if (codigoExistente)
            {
                MessageBox.Show("Ya existe una tarea con ese código. Ingrese un código diferente.");
                return;
            }

            Tarea nueva = new Tarea()
            {
                Codigo = nuevoCodigo,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                Fecha = dtpFecha.Value,
                Lugar = txtLugar.Text,
                Estado = cmbEstado.SelectedItem?.ToString() ?? "No definida"
            };

            listaTareas.Add(nueva);
            ActualizarGrid();
            MessageBox.Show("Tarea agregada correctamente.");
        }

        // EDITAR TAREA
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una tarea para editar.");
                return;
            }

            int index = dgvTareas.SelectedRows[0].Index;
            string nuevoCodigo = txtCodigo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nuevoCodigo))
            {
                MessageBox.Show("El código no puede estar vacío.");
                return;
            }

            // Buscar si existe otra tarea con el mismo código
            int existingIndex = listaTareas.FindIndex(t =>
                string.Equals(t.Codigo, nuevoCodigo, StringComparison.OrdinalIgnoreCase));

            if (existingIndex != -1 && existingIndex != index)
            {
                MessageBox.Show("Ya existe otra tarea con ese código. Ingrese un código diferente.");
                return;
            }

            // Si pasa las validaciones, actualizar la tarea
            listaTareas[index].Codigo = nuevoCodigo;
            listaTareas[index].Nombre = txtNombre.Text;
            listaTareas[index].Descripcion = txtDescripcion.Text;
            listaTareas[index].Fecha = dtpFecha.Value;
            listaTareas[index].Lugar = txtLugar.Text;
            listaTareas[index].Estado = cmbEstado.SelectedItem?.ToString() ?? "No definida";

            ActualizarGrid();
            MessageBox.Show("Tarea editada correctamente.");
        }

        // ELIMINAR TAREA
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count > 0)
            {
                int index = dgvTareas.SelectedRows[0].Index;
                listaTareas.RemoveAt(index);
                ActualizarGrid();
                MessageBox.Show("Tarea eliminada correctamente.");
            }
            else
            {
                MessageBox.Show("Seleccione una tarea para eliminar.");
            }
        }

        // CARGAR DATOS AL SELECCIONAR FILA
        private void dgvTareas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvTareas.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNombre.Text = dgvTareas.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtDescripcion.Text = dgvTareas.Rows[e.RowIndex].Cells[2].Value.ToString();
                dtpFecha.Value = (DateTime)dgvTareas.Rows[e.RowIndex].Cells[3].Value;
                txtLugar.Text = dgvTareas.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmbEstado.SelectedItem = dgvTareas.Rows[e.RowIndex].Cells[5].Value.ToString();
            }
        }

        private void dgvTareas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }
    }
}
