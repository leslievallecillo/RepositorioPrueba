using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Web.UI;
using Optica.Clases;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;

namespace Optica.Formularios
{
    public partial class Clientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEstadisticas();
                CargarClientes();
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            litTituloFormulario.Text = "Registrar Cliente";
            hfID_Cliente.Value = "0";
            hfID_ClienteNatural.Value = "0";
            hfID_ClienteJuridico.Value = "0";
            hfTipoCliente.Value = "Natural";
            pnlFormulario.Visible = true;
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            pnlFormulario.Visible = false;
            LimpiarFormulario();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener datos del formulario
                string direccion = txtDireccion.Text.Trim();
                string telefono = "505-" + txtTelefono.Text.Trim();
                string tipoCliente = hfTipoCliente.Value;

                MySqlConnection con = null;
                MySqlTransaction transaction = null;

                try
                {
                    con = new MySqlConnection(Conexion.CadenaConexion);
                    con.Open();
                    transaction = con.BeginTransaction();

                    int idCliente = Convert.ToInt32(hfID_Cliente.Value);

                    if (idCliente == 0)
                    {
                        // INSERT en tabla Clientes
                        string queryCliente = @"INSERT INTO Clientes (Direccion, Telefono, TipoCliente, FechaRegistro, Estado)
                                              VALUES (@Direccion, @Telefono, @TipoCliente, NOW(), 1);
                                              SELECT LAST_INSERT_ID();";

                        using (MySqlCommand cmd = new MySqlCommand(queryCliente, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Direccion", direccion);
                            cmd.Parameters.AddWithValue("@Telefono", telefono);
                            cmd.Parameters.AddWithValue("@TipoCliente", tipoCliente);

                            idCliente = Convert.ToInt32(cmd.ExecuteScalar());
                            hfID_Cliente.Value = idCliente.ToString();
                        }

                        // INSERT en tabla específica según el tipo de cliente
                        if (tipoCliente == "Natural")
                        {
                            string queryNatural = @"INSERT INTO ClienteNatural 
                                                  (ID_Cliente, PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido, Correo, Cedula, FechaRegistro, Estado)
                                                  VALUES (@ID_Cliente, @PrimerNombre, @SegundoNombre, @PrimerApellido, @SegundoApellido, @Correo, @Cedula, NOW(), 1);
                                                  SELECT LAST_INSERT_ID();";

                            using (MySqlCommand cmd = new MySqlCommand(queryNatural, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ID_Cliente", idCliente);
                                cmd.Parameters.AddWithValue("@PrimerNombre", txtPrimerNombre.Text.Trim());
                                cmd.Parameters.AddWithValue("@SegundoNombre", txtSegundoNombre.Text.Trim());
                                cmd.Parameters.AddWithValue("@PrimerApellido", txtPrimerApellido.Text.Trim());
                                cmd.Parameters.AddWithValue("@SegundoApellido", txtSegundoApellido.Text.Trim());
                                cmd.Parameters.AddWithValue("@Correo", txtCorreoNatural.Text.Trim());
                                cmd.Parameters.AddWithValue("@Cedula", txtCedula.Text.Trim());

                                int idNatural = Convert.ToInt32(cmd.ExecuteScalar());
                                hfID_ClienteNatural.Value = idNatural.ToString();
                            }
                        }
                        else // Jurídico
                        {
                            string queryJuridico = @"INSERT INTO ClienteJuridico 
                                                    (ID_Cliente, NombreClienteJuridico, Fecha, GiroNegocio, RUC, RepresentanteLegal, Correo, FechaRegistro, Estado)
                                                    VALUES (@ID_Cliente, @NombreClienteJuridico, @Fecha, @GiroNegocio, @RUC, @RepresentanteLegal, @Correo, NOW(), 1);
                                                    SELECT LAST_INSERT_ID();";

                            using (MySqlCommand cmd = new MySqlCommand(queryJuridico, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ID_Cliente", idCliente);
                                cmd.Parameters.AddWithValue("@NombreClienteJuridico", txtNombreClienteJuridico.Text.Trim());
                                cmd.Parameters.AddWithValue("@Fecha", string.IsNullOrEmpty(txtFechaJuridico.Text) ? (object)DBNull.Value : txtFechaJuridico.Text);
                                cmd.Parameters.AddWithValue("@GiroNegocio", txtGiroNegocio.Text.Trim());
                                cmd.Parameters.AddWithValue("@RUC", txtRUC.Text.Trim());
                                cmd.Parameters.AddWithValue("@RepresentanteLegal", txtRepresentanteLegal.Text.Trim());
                                cmd.Parameters.AddWithValue("@Correo", txtCorreoJuridico.Text.Trim());

                                int idJuridico = Convert.ToInt32(cmd.ExecuteScalar());
                                hfID_ClienteJuridico.Value = idJuridico.ToString();
                            }
                        }

                        transaction.Commit();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            "showSuccess('Cliente registrado correctamente.');", true);
                    }
                    else
                    {
                        // UPDATE en tabla Clientes
                        string queryCliente = @"UPDATE Clientes SET 
                                              Direccion = @Direccion, 
                                              Telefono = @Telefono, 
                                              TipoCliente = @TipoCliente
                                              WHERE ID_Cliente = @ID_Cliente";

                        using (MySqlCommand cmd = new MySqlCommand(queryCliente, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ID_Cliente", idCliente);
                            cmd.Parameters.AddWithValue("@Direccion", direccion);
                            cmd.Parameters.AddWithValue("@Telefono", telefono);
                            cmd.Parameters.AddWithValue("@TipoCliente", tipoCliente);

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                throw new Exception("No se encontró el cliente para actualizar.");
                            }
                        }

                        // UPDATE en tabla específica según el tipo de cliente
                        if (tipoCliente == "Natural")
                        {
                            string queryNatural = @"UPDATE ClienteNatural SET 
                                                  PrimerNombre = @PrimerNombre, 
                                                  SegundoNombre = @SegundoNombre, 
                                                  PrimerApellido = @PrimerApellido, 
                                                  SegundoApellido = @SegundoApellido, 
                                                  Correo = @Correo, 
                                                  Cedula = @Cedula
                                                  WHERE ID_ClienteNatural = @ID_ClienteNatural";

                            using (MySqlCommand cmd = new MySqlCommand(queryNatural, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ID_ClienteNatural", Convert.ToInt32(hfID_ClienteNatural.Value));
                                cmd.Parameters.AddWithValue("@PrimerNombre", txtPrimerNombre.Text.Trim());
                                cmd.Parameters.AddWithValue("@SegundoNombre", txtSegundoNombre.Text.Trim());
                                cmd.Parameters.AddWithValue("@PrimerApellido", txtPrimerApellido.Text.Trim());
                                cmd.Parameters.AddWithValue("@SegundoApellido", txtSegundoApellido.Text.Trim());
                                cmd.Parameters.AddWithValue("@Correo", txtCorreoNatural.Text.Trim());
                                cmd.Parameters.AddWithValue("@Cedula", txtCedula.Text.Trim());

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else // Jurídico
                        {
                            string queryJuridico = @"UPDATE ClienteJuridico SET 
                                                    NombreClienteJuridico = @NombreClienteJuridico, 
                                                    Fecha = @Fecha, 
                                                    GiroNegocio = @GiroNegocio, 
                                                    RUC = @RUC, 
                                                    RepresentanteLegal = @RepresentanteLegal, 
                                                    Correo = @Correo
                                                    WHERE ID_ClienteJuridico = @ID_ClienteJuridico";

                            using (MySqlCommand cmd = new MySqlCommand(queryJuridico, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ID_ClienteJuridico", Convert.ToInt32(hfID_ClienteJuridico.Value));
                                cmd.Parameters.AddWithValue("@NombreClienteJuridico", txtNombreClienteJuridico.Text.Trim());
                                cmd.Parameters.AddWithValue("@Fecha", string.IsNullOrEmpty(txtFechaJuridico.Text) ? (object)DBNull.Value : txtFechaJuridico.Text);
                                cmd.Parameters.AddWithValue("@GiroNegocio", txtGiroNegocio.Text.Trim());
                                cmd.Parameters.AddWithValue("@RUC", txtRUC.Text.Trim());
                                cmd.Parameters.AddWithValue("@RepresentanteLegal", txtRepresentanteLegal.Text.Trim());
                                cmd.Parameters.AddWithValue("@Correo", txtCorreoJuridico.Text.Trim());

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            "showSuccess('Cliente actualizado exitosamente.');", true);
                    }

                    pnlFormulario.Visible = false;
                    LimpiarFormulario();
                    CargarEstadisticas();
                    CargarClientes();
                }
                catch (MySqlException ex)
                {
                    if (transaction != null)
                        transaction.Rollback();

                    string mensajeError = "Error al guardar el cliente.";
                    if (ex.Number == 1062)
                    {
                        mensajeError = "Ya existe un cliente con los mismos datos.";
                    }

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        $"showError('{mensajeError}');", true);
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        transaction.Rollback();

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        $"showError('Error al procesar la solicitud: {ex.Message}');", true);
                }
                finally
                {
                    if (con != null && con.State == ConnectionState.Open)
                        con.Close();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    $"showError('Ocurrió un error inesperado: {ex.Message}');", true);
            }
            finally
            {
                // Rehabilitar el botón
                btnGuardar.Enabled = true;
                btnGuardar.Text = "Guardar Cliente";
            }
        }

        private void LimpiarFormulario()
        {
            txtDireccion.Text = "";
            txtTelefono.Text = "";
            txtPrimerNombre.Text = "";
            txtSegundoNombre.Text = "";
            txtPrimerApellido.Text = "";
            txtSegundoApellido.Text = "";
            txtCedula.Text = "";
            txtCorreoNatural.Text = "";
            txtNombreClienteJuridico.Text = "";
            txtFechaJuridico.Text = "";
            txtGiroNegocio.Text = "";
            txtRUC.Text = "";
            txtRepresentanteLegal.Text = "";
            txtCorreoJuridico.Text = "";
            hfTipoCliente.Value = "Natural";
        }

        protected void gvClientes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                int idCliente = Convert.ToInt32(e.CommandArgument);
                CargarClienteParaEditar(idCliente);
            }
            else if (e.CommandName == "CambiarEstado")
            {
                int idCliente = Convert.ToInt32(e.CommandArgument);
                CambiarEstadoCliente(idCliente);
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            List<ClienteModel> clientesFiltrados = FiltrarClientes();
            gvClientes.DataSource = clientesFiltrados;
            gvClientes.DataBind();

            ActualizarEstadisticasFiltradas(clientesFiltrados);
        }

        private void ActualizarEstadisticasFiltradas(List<ClienteModel> clientes)
        {
            int total = clientes.Count;
            int activos = clientes.FindAll(c => c.Estado).Count;
            int inactivos = clientes.FindAll(c => !c.Estado).Count;

            litTotalClientes.Text = total.ToString();
            litClientesActivos.Text = activos.ToString();
            litClientesInactivos.Text = inactivos.ToString();
        }

        private void CargarClienteParaEditar(int idCliente)
        {
            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                // Primero obtener datos de la tabla Clientes
                string queryCliente = "SELECT * FROM Clientes WHERE ID_Cliente = @ID_Cliente";
                
                using (MySqlCommand cmd = new MySqlCommand(queryCliente, con))
                {
                    cmd.Parameters.AddWithValue("@ID_Cliente", idCliente);
                    con.Open();

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hfID_Cliente.Value = dr["ID_Cliente"].ToString();
                            txtDireccion.Text = dr["Direccion"].ToString();

                            string telefonoCompleto = dr["Telefono"].ToString();
                            if (telefonoCompleto.StartsWith("505-") && telefonoCompleto.Length == 12)
                            {
                                txtTelefono.Text = telefonoCompleto.Substring(4);
                            }

                            string tipoCliente = dr["TipoCliente"].ToString();
                            hfTipoCliente.Value = tipoCliente;

                            dr.Close(); // Cerrar el primer DataReader

                            // Ahora cargar datos específicos según el tipo
                            if (tipoCliente == "Natural")
                            {
                                string queryNatural = "SELECT * FROM ClienteNatural WHERE ID_Cliente = @ID_Cliente";
                                using (MySqlCommand cmdNatural = new MySqlCommand(queryNatural, con))
                                {
                                    cmdNatural.Parameters.AddWithValue("@ID_Cliente", idCliente);
                                    using (MySqlDataReader drNatural = cmdNatural.ExecuteReader())
                                    {
                                        if (drNatural.Read())
                                        {
                                            hfID_ClienteNatural.Value = drNatural["ID_ClienteNatural"].ToString();
                                            txtPrimerNombre.Text = drNatural["PrimerNombre"].ToString();
                                            txtSegundoNombre.Text = drNatural["SegundoNombre"].ToString();
                                            txtPrimerApellido.Text = drNatural["PrimerApellido"].ToString();
                                            txtSegundoApellido.Text = drNatural["SegundoApellido"].ToString();
                                            txtCedula.Text = drNatural["Cedula"].ToString();
                                            txtCorreoNatural.Text = drNatural["Correo"].ToString();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                string queryJuridico = "SELECT * FROM ClienteJuridico WHERE ID_Cliente = @ID_Cliente";
                                using (MySqlCommand cmdJuridico = new MySqlCommand(queryJuridico, con))
                                {
                                    cmdJuridico.Parameters.AddWithValue("@ID_Cliente", idCliente);
                                    using (MySqlDataReader drJuridico = cmdJuridico.ExecuteReader())
                                    {
                                        if (drJuridico.Read())
                                        {
                                            hfID_ClienteJuridico.Value = drJuridico["ID_ClienteJuridico"].ToString();
                                            txtNombreClienteJuridico.Text = drJuridico["NombreClienteJuridico"].ToString();
                                            
                                            if (drJuridico["Fecha"] != DBNull.Value)
                                            {
                                                txtFechaJuridico.Text = Convert.ToDateTime(drJuridico["Fecha"]).ToString("yyyy-MM-dd");
                                            }
                                            
                                            txtGiroNegocio.Text = drJuridico["GiroNegocio"].ToString();
                                            txtRUC.Text = drJuridico["RUC"].ToString();
                                            txtRepresentanteLegal.Text = drJuridico["RepresentanteLegal"].ToString();
                                            txtCorreoJuridico.Text = drJuridico["Correo"].ToString();
                                        }
                                    }
                                }
                            }

                            litTituloFormulario.Text = "Editar Cliente";
                            pnlFormulario.Visible = true;
                        }
                    }
                }
            }
        }

        private void CargarEstadisticas()
        {
            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string query = @"SELECT 
                                COUNT(*) as TotalClientes,
                                IFNULL(SUM(CASE WHEN Estado = 1 THEN 1 ELSE 0 END), 0) as ClientesActivos,
                                IFNULL(SUM(CASE WHEN Estado = 0 THEN 1 ELSE 0 END), 0) as ClientesInactivos
                                FROM Clientes";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            litTotalClientes.Text = Convert.ToInt32(dr["TotalClientes"]).ToString();
                            litClientesActivos.Text = Convert.ToInt32(dr["ClientesActivos"]).ToString();
                            litClientesInactivos.Text = Convert.ToInt32(dr["ClientesInactivos"]).ToString();
                        }
                    }
                }
            }
        }

        private void CargarClientes()
        {
            List<ClienteModel> clientes = new List<ClienteModel>();

            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                // Primero obtener todos los clientes de la tabla principal
                string queryClientes = "SELECT * FROM Clientes ORDER BY FechaRegistro DESC";

                using (MySqlCommand cmd = new MySqlCommand(queryClientes, con))
                {
                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ClienteModel cliente = new ClienteModel
                            {
                                ID_Cliente = Convert.ToInt32(dr["ID_Cliente"]),
                                Direccion = dr["Direccion"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                TipoCliente = dr["TipoCliente"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            };

                            // Para cada cliente, obtener sus datos específicos
                            if (cliente.TipoCliente == "Natural")
                            {
                                CargarDatosNatural(cliente);
                            }
                            else
                            {
                                CargarDatosJuridico(cliente);
                            }

                            clientes.Add(cliente);
                        }
                    }
                }
            }

            gvClientes.DataSource = clientes;
            gvClientes.DataBind();
        }

        private void CargarDatosNatural(ClienteModel cliente)
        {
            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string query = "SELECT * FROM ClienteNatural WHERE ID_Cliente = @ID_Cliente";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID_Cliente", cliente.ID_Cliente);
                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            cliente.NombreCompleto = $"{dr["PrimerNombre"]} {dr["SegundoNombre"]} {dr["PrimerApellido"]} {dr["SegundoApellido"]}";
                            cliente.Cedula = dr["Cedula"].ToString();
                            cliente.CorreoNatural = dr["Correo"].ToString();
                        }
                    }
                }
            }
        }

        private void CargarDatosJuridico(ClienteModel cliente)
        {
            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string query = "SELECT * FROM ClienteJuridico WHERE ID_Cliente = @ID_Cliente";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID_Cliente", cliente.ID_Cliente);
                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            cliente.NombreClienteJuridico = dr["NombreClienteJuridico"].ToString();
                            cliente.RUC = dr["RUC"].ToString();
                            cliente.CorreoJuridico = dr["Correo"].ToString();
                        }
                    }
                }
            }
        }

        private List<ClienteModel> FiltrarClientes()
        {
            List<ClienteModel> clientes = new List<ClienteModel>();

            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string query = "SELECT * FROM Clientes WHERE 1=1";
                var parametros = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(ddlTipoCliente.SelectedValue))
                {
                    query += " AND TipoCliente = @TipoCliente";
                    parametros.Add(new MySqlParameter("@TipoCliente", ddlTipoCliente.SelectedValue));
                }

                if (!string.IsNullOrEmpty(ddlEstado.SelectedValue))
                {
                    query += " AND Estado = @Estado";
                    parametros.Add(new MySqlParameter("@Estado", ddlEstado.SelectedValue == "true"));
                }

                if (!string.IsNullOrWhiteSpace(txtFechaInicio.Text))
                {
                    if (DateTime.TryParse(txtFechaInicio.Text, out DateTime fechaInicio))
                    {
                        query += " AND FechaRegistro >= @FechaInicio";
                        parametros.Add(new MySqlParameter("@FechaInicio", fechaInicio.ToString("yyyy-MM-dd")));
                    }
                }

                if (!string.IsNullOrWhiteSpace(txtFechaFin.Text))
                {
                    if (DateTime.TryParse(txtFechaFin.Text, out DateTime fechaFin))
                    {
                        query += " AND FechaRegistro <= @FechaFin";
                        parametros.Add(new MySqlParameter("@FechaFin", fechaFin.ToString("yyyy-MM-dd")));
                    }
                }

                switch (ddlOrden.SelectedValue)
                {
                    case "fecha_asc": query += " ORDER BY FechaRegistro ASC"; break;
                    case "nombre_asc": query += " ORDER BY ID_Cliente ASC"; break;
                    case "nombre_desc": query += " ORDER BY ID_Cliente DESC"; break;
                    default: query += " ORDER BY FechaRegistro DESC"; break;
                }

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    foreach (var param in parametros)
                    {
                        cmd.Parameters.Add(param);
                    }

                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ClienteModel cliente = new ClienteModel
                            {
                                ID_Cliente = Convert.ToInt32(dr["ID_Cliente"]),
                                Direccion = dr["Direccion"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                TipoCliente = dr["TipoCliente"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            };

                            // Para cada cliente, obtener sus datos específicos
                            if (cliente.TipoCliente == "Natural")
                            {
                                CargarDatosNatural(cliente);
                            }
                            else
                            {
                                CargarDatosJuridico(cliente);
                            }

                            clientes.Add(cliente);
                        }
                    }
                }
            }

            // Aplicar filtro de búsqueda en memoria
            if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                string textoBusqueda = txtBuscar.Text.Trim().ToLower();
                clientes = clientes.FindAll(c =>
                    (c.TipoCliente == "Natural" && 
                     (c.NombreCompleto.ToLower().Contains(textoBusqueda) ||
                      c.Cedula.ToLower().Contains(textoBusqueda) ||
                      c.CorreoNatural.ToLower().Contains(textoBusqueda) ||
                      c.Telefono.ToLower().Contains(textoBusqueda))) ||
                    (c.TipoCliente == "Juridico" &&
                     (c.NombreClienteJuridico.ToLower().Contains(textoBusqueda) ||
                      c.RUC.ToLower().Contains(textoBusqueda) ||
                      c.CorreoJuridico.ToLower().Contains(textoBusqueda) ||
                      c.Telefono.ToLower().Contains(textoBusqueda)))
                );
            }

            return clientes;
        }

        private void CambiarEstadoCliente(int idCliente)
        {
            bool nuevoEstado = false;

            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string querySelect = "SELECT Estado FROM Clientes WHERE ID_Cliente = @ID_Cliente";
                using (MySqlCommand cmd = new MySqlCommand(querySelect, con))
                {
                    cmd.Parameters.AddWithValue("@ID_Cliente", idCliente);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        nuevoEstado = !Convert.ToBoolean(result);
                    }
                }
            }

            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string queryUpdate = "UPDATE Clientes SET Estado = @Estado WHERE ID_Cliente = @ID_Cliente";
                using (MySqlCommand cmd = new MySqlCommand(queryUpdate, con))
                {
                    cmd.Parameters.AddWithValue("@ID_Cliente", idCliente);
                    cmd.Parameters.AddWithValue("@Estado", nuevoEstado);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        string mensaje = $"Cliente {(nuevoEstado ? "activado" : "desactivado")} exitosamente";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            $"showSuccess('{mensaje}');", true);
                        CargarEstadisticas();
                        CargarClientes();
                    }
                }
            }
        }
    }

    public class ClienteModel
    {
        public int ID_Cliente { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string TipoCliente { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }
        
        // Propiedades para Cliente Natural
        public string NombreCompleto { get; set; }
        public string Cedula { get; set; }
        public string CorreoNatural { get; set; }
        
        // Propiedades para Cliente Jurídico
        public string NombreClienteJuridico { get; set; }
        public string RUC { get; set; }
        public string CorreoJuridico { get; set; }
    }
}