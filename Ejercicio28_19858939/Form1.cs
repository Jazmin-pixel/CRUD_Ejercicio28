using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio28_19858939
{
    public partial class Form1 : Form
    {
        //cadena
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\access\Empleados.accdb;Persist Security Info=False;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        //leer los datos
        private void CargarDatos() 
        {
            try
            {
                using (OleDbConnection conexion = new OleDbConnection(connectionString))
                {
                    string query = "SELECT * FROM Trabajadores";
                    OleDbDataAdapter adaptador = new OleDbDataAdapter(query, conexion);
                    DataTable dt = new DataTable();
                    adaptador.Fill(dt);
                    dgvTrabajadores.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        //metodos de apoyo
        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtSalario.Text))
            {
                MessageBox.Show("Por favor llena todos los campos.");
                return false;
            }
            return true;
        }

        private void LimpiarYRefrescar()
        {
            txtNombre.Clear();
            txtSalario.Clear();
            CargarDatos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    double salarioBase = double.Parse(txtSalario.Text);
                    double salarioAumento = salarioBase * 1.10; // Lógica Ejercicio 28

                    using (OleDbConnection conexion = new OleDbConnection(connectionString))
                    {
                        string query = "INSERT INTO Trabajadores (Nombre, SalarioActual, SalarioConAumento) VALUES (?, ?, ?)";
                        OleDbCommand cmd = new OleDbCommand(query, conexion);
                        cmd.Parameters.AddWithValue("?", txtNombre.Text);
                        cmd.Parameters.AddWithValue("?", salarioBase);
                        cmd.Parameters.AddWithValue("?", salarioAumento);

                        conexion.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Trabajador guardado con éxito.");
                        LimpiarYRefrescar();
                    }
                }
                catch (Exception ex)
                { 
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvTrabajadores.SelectedRows.Count > 0 && ValidarCampos())
            {
                int id = Convert.ToInt32(dgvTrabajadores.CurrentRow.Cells["ID"].Value);
                double salarioBase = double.Parse(txtSalario.Text);
                double salarioAumento = salarioBase * 1.10;

                try
                {
                    using (OleDbConnection conexion = new OleDbConnection(connectionString))
                    {
                        string query = "UPDATE Trabajadores SET Nombre = ?, SalarioActual = ?, SalarioConAumento = ? WHERE ID = ?";
                        OleDbCommand cmd = new OleDbCommand(query, conexion);
                        cmd.Parameters.AddWithValue("?", txtNombre.Text);
                        cmd.Parameters.AddWithValue("?", salarioBase);
                        cmd.Parameters.AddWithValue("?", salarioAumento);
                        cmd.Parameters.AddWithValue("?", id);

                        conexion.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Registro actualizado.");
                        LimpiarYRefrescar();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
            else 
            { 
                MessageBox.Show("Selecciona una fila para actualizar."); 
            }
        
        }

        private void btnAplicarAumentoMasivo_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection conexion = new OleDbConnection(connectionString))
                {
                    string query = "UPDATE Trabajadores SET SalarioConAumento = SalarioActual * 1.10";
                    OleDbCommand cmd = new OleDbCommand(query, conexion);
                    conexion.Open();
                    int filas = cmd.ExecuteNonQuery();
                    MessageBox.Show($"Se aplicó el aumento a {filas} trabajadores.");
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTrabajadores.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvTrabajadores.CurrentRow.Cells["ID"].Value);
                var confirmacion = MessageBox.Show("¿Eliminar este trabajador?", "Confirmar", MessageBoxButtons.YesNo);

                if (confirmacion == DialogResult.Yes)
                {
                    try
                    {
                        using (OleDbConnection conexion = new OleDbConnection(connectionString))
                        {
                            string query = "DELETE FROM Trabajadores WHERE ID = ?";
                            OleDbCommand cmd = new OleDbCommand(query, conexion);
                            cmd.Parameters.AddWithValue("?", id);

                            conexion.Open();
                            cmd.ExecuteNonQuery();
                            CargarDatos();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
