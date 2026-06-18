using System;
using System.Windows.Forms;

namespace Sistema_de_control_de_inventarios
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label labelID;
        private TextBox textBoxID;
        private Label labelNombre;
        private TextBox textBoxNombre;
        private Label labelCosto;
        private TextBox textBoxCostoUnitario;
        private Label labelCantidad;
        private TextBox textBoxCantidad;
        private Label labelFecha;
        private DateTimePicker dateTimePickerFecha;
        private Label labelMetodo;
        private ComboBox comboBoxMetodoValuacion;
        private ListBox listBoxInventario;
        private Button buttonAgregar;
        private Button buttonGuardar;
        private Button buttonCargar;
        private Button buttonEliminar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelID = new Label();
            textBoxID = new TextBox();
            labelNombre = new Label();
            textBoxNombre = new TextBox();
            labelCosto = new Label();
            textBoxCostoUnitario = new TextBox();
            labelCantidad = new Label();
            textBoxCantidad = new TextBox();
            labelFecha = new Label();
            dateTimePickerFecha = new DateTimePicker();
            labelMetodo = new Label();
            comboBoxMetodoValuacion = new ComboBox();
            listBoxInventario = new ListBox();
            buttonAgregar = new Button();
            buttonGuardar = new Button();
            buttonCargar = new Button();
            buttonEliminar = new Button();
            SuspendLayout();
            // 
            // labelID
            // 
            labelID.AutoSize = true;
            labelID.Location = new Point(12, 15);
            labelID.Name = "labelID";
            labelID.Size = new Size(27, 20);
            labelID.TabIndex = 0;
            labelID.Text = "ID:";
            // 
            // textBoxID
            // 
            textBoxID.Location = new Point(80, 12);
            textBoxID.Name = "textBoxID";
            textBoxID.Size = new Size(120, 27);
            textBoxID.TabIndex = 1;
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Location = new Point(12, 45);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(67, 20);
            labelNombre.TabIndex = 2;
            labelNombre.Text = "Nombre:";
            // 
            // textBoxNombre
            // 
            textBoxNombre.Location = new Point(80, 42);
            textBoxNombre.Name = "textBoxNombre";
            textBoxNombre.Size = new Size(200, 27);
            textBoxNombre.TabIndex = 3;
            // 
            // labelCosto
            // 
            labelCosto.AutoSize = true;
            labelCosto.Location = new Point(12, 75);
            labelCosto.Name = "labelCosto";
            labelCosto.Size = new Size(82, 20);
            labelCosto.TabIndex = 4;
            labelCosto.Text = "Costo unit.:";
            // 
            // textBoxCostoUnitario
            // 
            textBoxCostoUnitario.Location = new Point(100, 72);
            textBoxCostoUnitario.Name = "textBoxCostoUnitario";
            textBoxCostoUnitario.Size = new Size(120, 27);
            textBoxCostoUnitario.TabIndex = 5;
            textBoxCostoUnitario.TextChanged += textBoxCostoUnitario_TextChanged;
            // 
            // labelCantidad
            // 
            labelCantidad.AutoSize = true;
            labelCantidad.Location = new Point(12, 105);
            labelCantidad.Name = "labelCantidad";
            labelCantidad.Size = new Size(72, 20);
            labelCantidad.TabIndex = 6;
            labelCantidad.Text = "Cantidad:";
            // 
            // textBoxCantidad
            // 
            textBoxCantidad.Location = new Point(90, 102);
            textBoxCantidad.Name = "textBoxCantidad";
            textBoxCantidad.Size = new Size(80, 27);
            textBoxCantidad.TabIndex = 7;
            textBoxCantidad.TextChanged += textBoxCantidad_TextChanged;
            // 
            // labelFecha
            // 
            labelFecha.AutoSize = true;
            labelFecha.Location = new Point(12, 135);
            labelFecha.Name = "labelFecha";
            labelFecha.Size = new Size(103, 20);
            labelFecha.TabIndex = 8;
            labelFecha.Text = "Fecha ingreso:";
            // 
            // dateTimePickerFecha
            // 
            dateTimePickerFecha.Format = DateTimePickerFormat.Short;
            dateTimePickerFecha.Location = new Point(114, 135);
            dateTimePickerFecha.Name = "dateTimePickerFecha";
            dateTimePickerFecha.Size = new Size(200, 27);
            dateTimePickerFecha.TabIndex = 9;
            // 
            // labelMetodo
            // 
            labelMetodo.AutoSize = true;
            labelMetodo.Location = new Point(12, 165);
            labelMetodo.Name = "labelMetodo";
            labelMetodo.Size = new Size(65, 20);
            labelMetodo.TabIndex = 10;
            labelMetodo.Text = "Método:";
            // 
            // comboBoxMetodoValuacion
            // 
            comboBoxMetodoValuacion.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMetodoValuacion.Items.AddRange(new object[] { "PEPS", "UEPS" });
            comboBoxMetodoValuacion.Location = new Point(80, 162);
            comboBoxMetodoValuacion.Name = "comboBoxMetodoValuacion";
            comboBoxMetodoValuacion.Size = new Size(120, 28);
            comboBoxMetodoValuacion.TabIndex = 11;
            // 
            // listBoxInventario
            // 
            listBoxInventario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBoxInventario.Location = new Point(320, 12);
            listBoxInventario.Name = "listBoxInventario";
            listBoxInventario.Size = new Size(460, 344);
            listBoxInventario.TabIndex = 12;
            listBoxInventario.SelectedIndexChanged += listBoxInventario_SelectedIndexChanged;
            // 
            // buttonAgregar
            // 
            buttonAgregar.Location = new Point(12, 200);
            buttonAgregar.Name = "buttonAgregar";
            buttonAgregar.Size = new Size(75, 34);
            buttonAgregar.TabIndex = 13;
            buttonAgregar.Text = "Agregar";
            buttonAgregar.Click += buttonAgregar_Click;
            // 
            // buttonGuardar
            // 
            buttonGuardar.Location = new Point(12, 240);
            buttonGuardar.Name = "buttonGuardar";
            buttonGuardar.Size = new Size(75, 29);
            buttonGuardar.TabIndex = 15;
            buttonGuardar.Text = "Guardar";
            buttonGuardar.Click += buttonGuardar_Click;
            // 
            // buttonCargar
            // 
            buttonCargar.Location = new Point(110, 240);
            buttonCargar.Name = "buttonCargar";
            buttonCargar.Size = new Size(75, 29);
            buttonCargar.TabIndex = 16;
            buttonCargar.Text = "Cargar";
            buttonCargar.Click += buttonCargar_Click;
            // 
            // buttonEliminar
            // 
            buttonEliminar.Location = new Point(110, 200);
            buttonEliminar.Name = "buttonEliminar";
            buttonEliminar.Size = new Size(75, 34);
            buttonEliminar.TabIndex = 14;
            buttonEliminar.Text = "Eliminar";
            buttonEliminar.Click += buttonEliminar_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(labelID);
            Controls.Add(textBoxID);
            Controls.Add(labelNombre);
            Controls.Add(textBoxNombre);
            Controls.Add(labelCosto);
            Controls.Add(textBoxCostoUnitario);
            Controls.Add(labelCantidad);
            Controls.Add(textBoxCantidad);
            Controls.Add(labelFecha);
            Controls.Add(dateTimePickerFecha);
            Controls.Add(labelMetodo);
            Controls.Add(comboBoxMetodoValuacion);
            Controls.Add(listBoxInventario);
            Controls.Add(buttonAgregar);
            Controls.Add(buttonEliminar);
            Controls.Add(buttonGuardar);
            Controls.Add(buttonCargar);
            Name = "Form1";
            Text = "Sistema de control de inventarios";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
