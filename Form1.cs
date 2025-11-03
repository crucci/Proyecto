using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;
using TiendaGM;

namespace TiendaGM_Forms
{
    /// <summary>
    /// Formulario principal del sistema de gestión del Bufete de Abogados.
    /// Permite realizar operaciones CRUD sobre la tabla 'casos' en MySQL.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Cuadro de texto para el campo ID (clave primaria).
        /// </summary>
        private TextBox txtId;

        /// <summary>
        /// Constructor del formulario. Inicializa componentes y crea el campo oculto txtId si no existe.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            if (txtId == null)
            {
                txtId = new TextBox();
                txtId.Name = "txtId";
                txtId.Visible = false;
                Controls.Add(txtId);
            }
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el label1.
        /// </summary>
        private void label1_Click(object sender, EventArgs e) { }

        /// <summary>
        /// Evento que se ejecuta al modificar el texto del campo Código.
        /// </summary>
        private void txtCodigo_TextChanged(object sender, EventArgs e) { }

        /// <summary>
        /// Evento que se ejecuta cuando el formulario se carga.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e) { }

        /// <summary>
        /// Limpia todos los campos del formulario.
        /// </summary>
        private void LimpiarCampos()
        {
            txtid.Text = "";
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            txtPrecioPublico.Text = "";
            txtExistencias.Text = "";
        }

        /// <summary>
        /// Busca un caso en la base de datos por su código y llena los campos si se encuentra.
        /// </summary>
        /// <param name="sender">Objeto que envía el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text;

            string sql = "SELECT id, codigo, nombre_cliente, descripcion, precio_publico, existencia " +
                         "FROM casos WHERE codigo = @codigo LIMIT 1";

            using (MySqlConnection conexionBD = Conexion.conexion())
            {
                conexionBD.Open();
                try
                {
                    MySqlCommand comando = new MySqlCommand(sql, conexionBD);
                    comando.Parameters.AddWithValue("@codigo", codigo);

                    using (MySqlDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtid.Text = reader["id"].ToString();
                            txtCodigo.Text = reader["codigo"].ToString();
                            txtNombre.Text = reader["nombre_cliente"].ToString();
                            txtDescripcion.Text = reader["descripcion"].ToString();
                            txtPrecioPublico.Text = reader["precio_publico"].ToString();
                            txtExistencias.Text = reader["existencia"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("No se encontraron registros.");
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al buscar: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Guarda un nuevo registro de caso en la base de datos.
        /// </summary>
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                String codigo = txtCodigo.Text;
                String nombre = txtNombre.Text;
                String descripcion = txtDescripcion.Text;
                double precio_publico = double.Parse(txtPrecioPublico.Text);
                int existencias = int.Parse(txtExistencias.Text);

                if (codigo != "" && nombre != "" && descripcion != "" && precio_publico > 0 && existencias > 0)
                {
                    string sql = "INSERT INTO casos (codigo, nombre_cliente, descripcion, precio_publico, existencia) " +
                                 "VALUES (@codigo, @nombre, @descripcion, @precio, @existencias)";
                    MySqlConnection conexionBD = Conexion.conexion();
                    conexionBD.Open();

                    try
                    {
                        MySqlCommand comando = new MySqlCommand(sql, conexionBD);
                        comando.Parameters.AddWithValue("@codigo", codigo);
                        comando.Parameters.AddWithValue("@nombre", nombre);
                        comando.Parameters.AddWithValue("@descripcion", descripcion);
                        comando.Parameters.AddWithValue("@precio", precio_publico);
                        comando.Parameters.AddWithValue("@existencias", existencias);

                        comando.ExecuteNonQuery();
                        MessageBox.Show("Registro guardado correctamente.");

                        LimpiarCampos();
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Error al guardar: " + ex.Message);
                    }
                    finally
                    {
                        conexionBD.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Debe completar todos los campos correctamente.");
                }
            }
            catch (FormatException fex)
            {
                MessageBox.Show("Datos incorrectos: " + fex.Message);
            }
        }

        /// <summary>
        /// Elimina un registro existente de la base de datos según el ID.
        /// </summary>
        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtid.Text))
            {
                MessageBox.Show("Por favor, busca un producto para poder eliminarlo.");
                return;
            }

            DialogResult confirmacion = MessageBox.Show("¿Estás seguro de que quieres eliminar este registro?",
                "Confirmar eliminación", MessageBoxButtons.YesNo);

            if (confirmacion == DialogResult.Yes)
            {
                string id = txtid.Text;
                string sql = "DELETE FROM casos WHERE id = @id";

                MySqlConnection conexionBD = Conexion.conexion();
                conexionBD.Open();

                try
                {
                    MySqlCommand comando = new MySqlCommand(sql, conexionBD);
                    comando.Parameters.AddWithValue("@id", id);
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Registro eliminado correctamente.");
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el registro a eliminar.");
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
                finally
                {
                    conexionBD.Close();
                }
            }
        }

        /// <summary>
        /// Actualiza un registro existente en la base de datos.
        /// </summary>
        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtid.Text))
            {
                MessageBox.Show("Primero debes buscar un producto para actualizar.");
                return;
            }

            try
            {
                string id = txtid.Text;
                string codigo = txtCodigo.Text;
                string nombre = txtNombre.Text;
                string descripcion = txtDescripcion.Text;
                double precio_publico = double.Parse(txtPrecioPublico.Text);
                int existencias = int.Parse(txtExistencias.Text);

                string sql = "UPDATE casos SET codigo=@codigo, nombre_cliente=@nombre, descripcion=@descripcion, " +
                             "precio_publico=@precio, existencia=@existencias WHERE id=@id";

                MySqlConnection conexionBD = Conexion.conexion();
                conexionBD.Open();

                try
                {
                    MySqlCommand comando = new MySqlCommand(sql, conexionBD);
                    comando.Parameters.AddWithValue("@codigo", codigo);
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@descripcion", descripcion);
                    comando.Parameters.AddWithValue("@precio", precio_publico);
                    comando.Parameters.AddWithValue("@existencias", existencias);
                    comando.Parameters.AddWithValue("@id", id);

                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Registro actualizado exitosamente.");
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el registro para actualizar.");
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al actualizar: " + ex.Message);
                }
                finally
                {
                    conexionBD.Close();
                }
            }
            catch (FormatException fex)
            {
                MessageBox.Show("Datos incorrectos, revisa los campos: " + fex.Message);
            }
        }

        /// <summary>
        /// Limpia los campos del formulario al presionar el botón correspondiente.
        /// </summary>
        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Conecta a la base de datos MySQL para verificar la conexión.
        /// </summary>
        private void btnConectar_Click_1(object sender, EventArgs e)
        {
            MySqlConnection conexionBD = Conexion.conexion();
            conexionBD.Open();
            MessageBox.Show("Conexión exitosa con la base de datos.");
        }
    }
}
