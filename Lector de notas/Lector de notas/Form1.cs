using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace Lector_de_notas
{
    [DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]
    public partial class Form1 : Form
    {
        private string rutaArchivo = "alumnos.csv";
        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGrindView();
            CargarDatosEnTabla();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guardarBtn_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string nota = txtNota.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(nota))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }
            string linea = $"{nombre}, {apellido}, {nota}";
            try
            {
                //crear el archivo con encabezado si no existe
                if (!File.Exists(rutaArchivo))
                {
                    File.AppendAllText(rutaArchivo, "Nombre,Apellido,Nota\n");
                }
                //agregar linea al archivo
                File.AppendAllText(rutaArchivo, linea + Environment.NewLine);
                MessageBox.Show("Registro guardado correctamente", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //limiar campos:
                txtNombre.Clear();
                txtApellido.Clear();
                txtNota.Clear();
                txtNombre.Focus();

                //Actualizar Tabla:
                CargarDatosEnTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        //Configurar columnas del DataGridView:
        private void ConfigurarDataGrindView()
        {
            //Dibujado de columnas en Grid:
            dgvAlumnos.ColumnCount = 3;
            dgvAlumnos.Columns[0].Name = "Nombre";
            dgvAlumnos.Columns[1].Name = "Apellido";
            dgvAlumnos.Columns[2].Name = "Nota";

            dgvAlumnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlumnos.AllowUserToAddRows = false;
            dgvAlumnos.ReadOnly = true;
        }
        //Leer el cvs y mostrar en DataGridView:
        private void CargarDatosEnTabla()
        {
            dgvAlumnos.Rows.Clear();

            if (!File.Exists(rutaArchivo))
            {
                return;
            }
                try
                {
                    string[] lineas = File.ReadAllLines(rutaArchivo);
                    //Saltar la primera línea (encabezado)
                    for (int i = 1; i < lineas.Length; i++)
                    {
                        string[] campos = lineas[i].Split(',');
                        if (campos.Length == 3)
                        {
                            dgvAlumnos.Rows.Add(campos[0], campos[1], campos[2]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer el archivo: " + ex.Message, "Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            
        }

        private string GetDebuggerDisplay()
        {
            return ToString();
        }

        private void dgvAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}