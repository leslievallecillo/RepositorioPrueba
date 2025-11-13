using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Web.UI;
using Optica.Clases;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using System.IO;

namespace Optica.Formularios
{
    public partial class Empresa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEstadisticas();
                CargarEmpresas();
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            litTituloFormulario.Text = "Registrar Empresa";
            hfID_Empresa.Value = "0";
            pnlFormulario.Visible = true;
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            pnlFormulario.Visible = false;
            LimpiarFormulario();
        }

        protected void btnSubirLogo_Click(object sender, EventArgs e)
        {
            if (fuLogo.HasFile)
            {
                string extension = Path.GetExtension(fuLogo.FileName).ToLower();
                string[] permitidos = { ".jpg", ".jpeg", ".png", ".gif" };

                if (!Array.Exists(permitidos, ext => ext == extension))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "showError('Solo se permiten imágenes JPG, PNG o GIF.');", true);
                    return;
                }

                if (fuLogo.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "showError('El logo no debe superar los 2MB.');", true);
                    return;
                }

                try
                {
            
                    string nombreArchivo = "logo_" + DateTime.Now.Ticks + extension;
                    string carpeta = Server.MapPath("~/Uploads/Logos/");

                    // Crear carpeta si no existe
                    if (!Directory.Exists(carpeta))
                    {
                        Directory.CreateDirectory(carpeta);
                    }

                    string rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                    // Guardar el archivo en el servidor
                    fuLogo.SaveAs(rutaCompleta);

                    // Mostrar vista previa en pantalla
                    string rutaRelativa = "~/Uploads/Logos/" + nombreArchivo;
                    imgLogo.ImageUrl = rutaRelativa;

                    // Guardar en Session para persistir entre postbacks
                    Session["LogoEmpresaTemp"] = rutaRelativa;

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "showSuccess('Logo cargado correctamente.');", true);
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        $"showError('Error al subir el logo: {ex.Message}');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "showError('Seleccione una imagen.');", true);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Habilitar botón en caso de error
                btnGuardar.Enabled = true;
                btnGuardar.Text = "Guardar Empresa";

                // Validar todos los campos
                string errores = ValidarCampos();
                if (!string.IsNullOrEmpty(errores))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        $"showError('{errores}');", true);
                    return;
                }

                // Obtener datos del formulario
                string nombre = LimpiarTexto(txtNombre.Text.Trim());
                string ruc = LimpiarRUC(txtRUC.Text.Trim());
                string direccion = LimpiarTexto(txtDireccion.Text.Trim());
                string telefono = LimpiarTelefono("505" + txtTelefono.Text.Trim());
                string correo = LimpiarCorreo(txtCorreo.Text.Trim());

                // Obtener el logo de Session
                string logoRuta = Session["LogoEmpresaTemp"] != null ?
                    Session["LogoEmpresaTemp"].ToString() : "~/Images/default-logo.png";

                // Crear objeto empresa
                var empresa = new EmpresaModel
                {
                    ID_Empresa = Convert.ToInt32(hfID_Empresa.Value),
                    Nombre = nombre,
                    RUC = ruc,
                    Direccion = direccion,
                    Telefono = telefono,
                    Correo = correo,
                    FechaRegistro = DateTime.Now,
                    LogoRuta = logoRuta
                };

                // Validar duplicados
                string errorDuplicado = ValidarDuplicados(empresa);
                if (!string.IsNullOrEmpty(errorDuplicado))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        $"showError('{errorDuplicado}');", true);
                    return;
                }

                // Guardar en base de datos
                MySqlConnection con = null;
                MySqlTransaction transaction = null;

                try
                {
                    con = new MySqlConnection(Conexion.CadenaConexion);
                    con.Open();
                    transaction = con.BeginTransaction();

                    if (empresa.ID_Empresa == 0)
                    {
                        // INSERT
                        string query = @"INSERT INTO Empresa (Nombre, RUC, Direccion, Telefono, Correo, FechaRegistro, Estado, LogoRuta)
                                        VALUES (@Nombre, @RUC, @Direccion, @Telefono, @Correo, @FechaRegistro, 1, @LogoRuta);
                                        SELECT LAST_INSERT_ID();";

                        using (MySqlCommand cmd = new MySqlCommand(query, con, transaction))
                        {
                            AgregarParametrosEmpresa(cmd, empresa);
                            cmd.Parameters.AddWithValue("@FechaRegistro", empresa.FechaRegistro);
                            cmd.Parameters.AddWithValue("@LogoRuta", empresa.LogoRuta);

                            ulong nuevoId = Convert.ToUInt64(cmd.ExecuteScalar());
                            transaction.Commit();

                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                "showSuccess('Empresa registrada correctamente.');", true);
                        }
                    }
                    else
                    {
                        // UPDATE - Si hay un nuevo logo, actualizarlo
                        string query = @"UPDATE Empresa SET 
                                        Nombre = @Nombre, 
                                        RUC = @RUC, 
                                        Direccion = @Direccion, 
                                        Telefono = @Telefono, 
                                        Correo = @Correo";

                        // Solo actualizar el logo si se subió uno nuevo
                        if (Session["LogoEmpresaTemp"] != null &&
                            Session["LogoEmpresaTemp"].ToString() != "~/Images/default-logo.png")
                        {
                            query += ", LogoRuta = @LogoRuta";
                        }

                        query += " WHERE ID_Empresa = @ID_Empresa";

                        using (MySqlCommand cmd = new MySqlCommand(query, con, transaction))
                        {
                            AgregarParametrosEmpresa(cmd, empresa);
                            cmd.Parameters.AddWithValue("@ID_Empresa", empresa.ID_Empresa);

                            // Solo agregar parámetro de logo si se está actualizando
                            if (Session["LogoEmpresaTemp"] != null &&
                                Session["LogoEmpresaTemp"].ToString() != "~/Images/default-logo.png")
                            {
                                cmd.Parameters.AddWithValue("@LogoRuta", empresa.LogoRuta);
                            }

                            int rowsAffected = cmd.ExecuteNonQuery();
                            transaction.Commit();

                            if (rowsAffected > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                    "showSuccess('Empresa actualizada exitosamente.');", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                                    "showError('No se encontró la empresa para actualizar.');", true);
                                return;
                            }
                        }
                    }

                    // Limpiar Session después de guardar
                    Session.Remove("LogoEmpresaTemp");

                    pnlFormulario.Visible = false;
                    LimpiarFormulario();
                    CargarEstadisticas();
                    CargarEmpresas();
                }
                catch (MySqlException ex)
                {
                    if (transaction != null)
                        transaction.Rollback();

                    string mensajeError = "Error al guardar la empresa.";
                    if (ex.Number == 1062)
                    {
                        mensajeError = "Ya existe una empresa con los mismos datos.";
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
        }

        private string ValidarCampos()
        {
            List<string> errores = new List<string>();

            // Validar Nombre
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrWhiteSpace(nombre))
            {
                errores.Add("El nombre de la empresa no puede estar vacío.");
            }
            else if (nombre.Length > 100)
            {
                errores.Add("El nombre no puede tener más de 100 caracteres.");
            }
            else if (!Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s\.&]+$"))
            {
                errores.Add("El nombre solo puede contener letras, espacios, puntos (.) y ampersand (&).");
            }

            // Validar RUC
            string ruc = txtRUC.Text.Trim();
            if (string.IsNullOrEmpty(ruc) || string.IsNullOrWhiteSpace(ruc))
            {
                errores.Add("El RUC no puede estar vacío.");
            }
            else if (ruc.Length < 10 || ruc.Length > 16)
            {
                errores.Add("El RUC debe tener entre 10 y 16 caracteres.");
            }
            else if (!Regex.IsMatch(ruc, @"^[a-zA-Z0-9]+$"))
            {
                errores.Add("El RUC solo puede contener letras y números.");
            }

            // Validar Dirección
            string direccion = txtDireccion.Text.Trim();
            if (string.IsNullOrEmpty(direccion) || string.IsNullOrWhiteSpace(direccion))
            {
                errores.Add("La dirección no puede estar vacía.");
            }
            else if (direccion.Length > 200)
            {
                errores.Add("La dirección no puede tener más de 200 caracteres.");
            }

            // Validar Teléfono
            string telefono = txtTelefono.Text.Trim();
            if (string.IsNullOrEmpty(telefono) || string.IsNullOrWhiteSpace(telefono))
            {
                errores.Add("El teléfono no puede estar vacío.");
            }
            else if (telefono.Length != 8)
            {
                errores.Add("El teléfono debe tener 8 dígitos.");
            }
            else if (!Regex.IsMatch(telefono, @"^[2578]\d{7}$"))
            {
                errores.Add("El teléfono debe comenzar con 2, 5, 7 u 8 y contener solo números.");
            }

            // Validar Correo
            string correo = txtCorreo.Text.Trim();
            if (string.IsNullOrEmpty(correo) || string.IsNullOrWhiteSpace(correo))
            {
                errores.Add("El correo no puede estar vacío.");
            }
            else if (correo.Length > 100)
            {
                errores.Add("El correo no puede tener más de 100 caracteres.");
            }
            else if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errores.Add("El formato del correo no es válido.");
            }

            return string.Join("\\n", errores);
        }

        private string LimpiarTexto(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto;
            texto = Regex.Replace(texto, @"[^\w\s\.&,áéíóúÁÉÍÓÚñÑ\-]", "");
            texto = Regex.Replace(texto, @"\s+", " ");
            return texto.Trim();
        }

        private string LimpiarRUC(string ruc)
        {
            if (string.IsNullOrEmpty(ruc)) return ruc;
            return Regex.Replace(ruc, @"[^a-zA-Z0-9]", "");
        }

        private string LimpiarTelefono(string telefono)
        {
            if (string.IsNullOrEmpty(telefono)) return telefono;
            telefono = Regex.Replace(telefono, @"[^\d+]", "");
            if (telefono.StartsWith("505") && telefono.Length == 11)
            {
                telefono = "+" + telefono;
            }
            return telefono;
        }

        private string LimpiarCorreo(string correo)
        {
            if (string.IsNullOrEmpty(correo)) return correo;
            correo = correo.Replace(" ", "");
            correo = Regex.Replace(correo, @"[^\w@\.\-]", "");
            return correo.Trim().ToLower();
        }

        private void AgregarParametrosEmpresa(MySqlCommand cmd, EmpresaModel empresa)
        {
            cmd.Parameters.AddWithValue("@Nombre", empresa.Nombre);
            cmd.Parameters.AddWithValue("@RUC", empresa.RUC);
            cmd.Parameters.AddWithValue("@Direccion",
                string.IsNullOrEmpty(empresa.Direccion) ? (object)DBNull.Value : empresa.Direccion);
            cmd.Parameters.AddWithValue("@Telefono", empresa.Telefono);
            cmd.Parameters.AddWithValue("@Correo", empresa.Correo);
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtRUC.Text = "";
            txtDireccion.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";
            imgLogo.ImageUrl = "~/Images/default-logo.png";
            Session.Remove("LogoEmpresaTemp");
            fuLogo.Attributes.Clear();
        }

        protected void gvEmpresas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                int idEmpresa = Convert.ToInt32(e.CommandArgument);
                CargarEmpresaParaEditar(idEmpresa);
            }
            else if (e.CommandName == "CambiarEstado")
            {
                int idEmpresa = Convert.ToInt32(e.CommandArgument);
                CambiarEstadoEmpresa(idEmpresa);
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            List<EmpresaModel> empresasFiltradas = FiltrarEmpresas();
            gvEmpresas.DataSource = empresasFiltradas;
            gvEmpresas.DataBind();

            ActualizarEstadisticasFiltradas(empresasFiltradas);
        }

        private void ActualizarEstadisticasFiltradas(List<EmpresaModel> empresas)
        {
            int total = empresas.Count;
            int activas = empresas.FindAll(e => e.Estado).Count;
            int inactivas = empresas.FindAll(e => !e.Estado).Count;

            litTotalEmpresas.Text = total.ToString();
            litEmpresasActivas.Text = activas.ToString();
            litEmpresasInactivas.Text = inactivas.ToString();
        }

        private void CargarEmpresaParaEditar(int idEmpresa)
        {
            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string query = "SELECT * FROM Empresa WHERE ID_Empresa = @ID_Empresa";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID_Empresa", idEmpresa);
                    con.Open();

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hfID_Empresa.Value = dr["ID_Empresa"].ToString();
                            txtNombre.Text = dr["Nombre"].ToString();
                            txtRUC.Text = dr["RUC"].ToString();
                            txtDireccion.Text = dr["Direccion"].ToString();

                            string telefonoCompleto = dr["Telefono"].ToString();
                            if (telefonoCompleto.StartsWith("+505") && telefonoCompleto.Length == 12)
                            {
                                txtTelefono.Text = telefonoCompleto.Substring(4);
                            }
                            else if (telefonoCompleto.StartsWith("505") && telefonoCompleto.Length == 11)
                            {
                                txtTelefono.Text = telefonoCompleto.Substring(3);
                            }
                            else
                            {
                                txtTelefono.Text = telefonoCompleto;
                            }

                            txtCorreo.Text = dr["Correo"].ToString();

                            // Cargar el logo si existe
                            if (dr["LogoRuta"] != DBNull.Value && !string.IsNullOrEmpty(dr["LogoRuta"].ToString()))
                            {
                                string logoRuta = dr["LogoRuta"].ToString();
                                imgLogo.ImageUrl = logoRuta;
                                Session["LogoEmpresaTemp"] = logoRuta;
                            }
                            else
                            {
                                imgLogo.ImageUrl = "~/Images/default-logo.png";
                            }

                            litTituloFormulario.Text = "Editar Empresa";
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
                                COUNT(*) as TotalEmpresas,
                                IFNULL(SUM(CASE WHEN Estado = 1 THEN 1 ELSE 0 END), 0) as EmpresasActivas,
                                IFNULL(SUM(CASE WHEN Estado = 0 THEN 1 ELSE 0 END), 0) as EmpresasInactivas
                                FROM Empresa";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            litTotalEmpresas.Text = Convert.ToInt32(dr["TotalEmpresas"]).ToString();
                            litEmpresasActivas.Text = Convert.ToInt32(dr["EmpresasActivas"]).ToString();
                            litEmpresasInactivas.Text = Convert.ToInt32(dr["EmpresasInactivas"]).ToString();
                        }
                    }
                }
            }
        }

        private void CargarEmpresas()
        {
            List<EmpresaModel> empresas = new List<EmpresaModel>();

            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string query = @"SELECT * FROM Empresa ORDER BY FechaRegistro DESC";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            empresas.Add(new EmpresaModel
                            {
                                ID_Empresa = Convert.ToInt32(dr["ID_Empresa"]),
                                Nombre = dr["Nombre"].ToString(),
                                RUC = dr["RUC"].ToString(),
                                Direccion = dr["Direccion"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                                Estado = Convert.ToBoolean(dr["Estado"]),
                                LogoRuta = dr["LogoRuta"] != DBNull.Value ? dr["LogoRuta"].ToString() : "~/Images/default-logo.png"
                            });
                        }
                    }
                }
            }

            gvEmpresas.DataSource = empresas;
            gvEmpresas.DataBind();
        }

        private List<EmpresaModel> FiltrarEmpresas()
        {
            List<EmpresaModel> empresas = new List<EmpresaModel>();

            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string query = @"SELECT * FROM Empresa WHERE 1=1";
                var parametros = new List<MySqlParameter>();

                if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    string textoBusqueda = $"%{LimpiarTexto(txtBuscar.Text.Trim())}%";
                    query += @" AND (Nombre LIKE @Busqueda 
                                OR RUC LIKE @Busqueda 
                                OR Telefono LIKE @Busqueda 
                                OR Correo LIKE @Busqueda)";
                    parametros.Add(new MySqlParameter("@Busqueda", textoBusqueda));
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
                    case "nombre_asc": query += " ORDER BY Nombre ASC"; break;
                    case "nombre_desc": query += " ORDER BY Nombre DESC"; break;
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
                            empresas.Add(new EmpresaModel
                            {
                                ID_Empresa = Convert.ToInt32(dr["ID_Empresa"]),
                                Nombre = dr["Nombre"].ToString(),
                                RUC = dr["RUC"].ToString(),
                                Direccion = dr["Direccion"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                                Estado = Convert.ToBoolean(dr["Estado"]),
                                LogoRuta = dr["LogoRuta"] != DBNull.Value ? dr["LogoRuta"].ToString() : "~/Images/default-logo.png"
                            });
                        }
                    }
                }
            }

            return empresas;
        }

        private void CambiarEstadoEmpresa(int idEmpresa)
        {
            bool nuevoEstado = false;

            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string querySelect = "SELECT Estado FROM Empresa WHERE ID_Empresa = @ID_Empresa";
                using (MySqlCommand cmd = new MySqlCommand(querySelect, con))
                {
                    cmd.Parameters.AddWithValue("@ID_Empresa", idEmpresa);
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
                string queryUpdate = "UPDATE Empresa SET Estado = @Estado WHERE ID_Empresa = @ID_Empresa";
                using (MySqlCommand cmd = new MySqlCommand(queryUpdate, con))
                {
                    cmd.Parameters.AddWithValue("@ID_Empresa", idEmpresa);
                    cmd.Parameters.AddWithValue("@Estado", nuevoEstado);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        string mensaje = $"Empresa {(nuevoEstado ? "activada" : "desactivada")} exitosamente";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            $"showSuccess('{mensaje}');", true);
                        CargarEstadisticas();
                        CargarEmpresas();
                    }
                }
            }
        }

        private string ValidarDuplicados(EmpresaModel empresa)
        {
            using (MySqlConnection con = new MySqlConnection(Conexion.CadenaConexion))
            {
                string query = @"SELECT 
                                CASE 
                                    WHEN RUC = @RUC THEN 'RUC'
                                    WHEN Telefono = @Telefono THEN 'Teléfono'
                                    WHEN Correo = @Correo THEN 'Correo'
                                END as CampoDuplicado
                                FROM Empresa 
                                WHERE (RUC = @RUC OR Telefono = @Telefono OR Correo = @Correo)
                                AND ID_Empresa != @ID_Empresa
                                LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RUC", empresa.RUC);
                    cmd.Parameters.AddWithValue("@Telefono", empresa.Telefono);
                    cmd.Parameters.AddWithValue("@Correo", empresa.Correo);
                    cmd.Parameters.AddWithValue("@ID_Empresa", empresa.ID_Empresa);

                    con.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string campoDuplicado = dr["CampoDuplicado"].ToString();
                            return $"Ya existe una empresa con el mismo {campoDuplicado}";
                        }
                    }
                }
            }

            return "";
        }
    }

    public class EmpresaModel
    {
        public int ID_Empresa { get; set; }
        public string Nombre { get; set; }
        public string RUC { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }
        public string LogoRuta { get; set; }
    }
}