using System;
using System.Data;
using System.Web;
using System.Web.Security;
using MySql.Data.MySqlClient;
using Optica.Clases;

namespace Optica.Formularios
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevenir cache del login
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            // Si viene de logout, limpiar todo
            if (!string.IsNullOrEmpty(Request.QueryString["logout"]))
            {
                CerrarSesionCompleta();
            }

            // Solo redirigir si NO viene de logout y tiene sesión válida
            if (Session["UsuarioID"] != null && string.IsNullOrEmpty(Request.QueryString["logout"]))
            {
                Response.Redirect("/Formularios/Default.aspx", false);
            }

            if (!IsPostBack)
            {
                lblUsuarioError.Visible = false;
                lblClaveError.Visible = false;
            }
        }

        // NUEVO MÉTODO: Cerrar sesión completa
        private void CerrarSesionCompleta()
        {
            string sessionID = Session?.SessionID;
            string usuarioID = Session?["UsuarioID"]?.ToString();

            // Limpiar sesión primero
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();

            // Luego cerrar en base de datos
            if (!string.IsNullOrEmpty(usuarioID) && !string.IsNullOrEmpty(sessionID))
            {
                CerrarSesionEnBaseDeDatos(Convert.ToInt32(usuarioID), sessionID);
            }
        }

        // NUEVO MÉTODO: Cerrar sesión en base de datos
        private void CerrarSesionEnBaseDeDatos(int usuarioID, string sessionID)
        {
            using (MySqlConnection conexion = new MySqlConnection(Conexion.CadenaConexion))
            {
                try
                {
                    conexion.Open();

                    // 1. Cerrar la sesión específica en SesionUsuario
                    string queryCerrarSesion = @"
                        UPDATE SesionUsuario 
                        SET Estado = 'Cerrada', FechaFin = NOW() 
                        WHERE ID_Usuario = @UsuarioID AND SessionID = @SessionID";

                    using (MySqlCommand comando = new MySqlCommand(queryCerrarSesion, conexion))
                    {
                        comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                        comando.Parameters.AddWithValue("@SessionID", sessionID);
                        comando.ExecuteNonQuery();
                    }

                    // 2. Actualizar estado del usuario SOLO si no hay otras sesiones activas
                    string queryVerificarSesiones = @"
                        SELECT COUNT(*) FROM SesionUsuario 
                        WHERE ID_Usuario = @UsuarioID AND Estado = 'Activa'";

                    int sesionesActivas = 0;
                    using (MySqlCommand comando = new MySqlCommand(queryVerificarSesiones, conexion))
                    {
                        comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                        sesionesActivas = Convert.ToInt32(comando.ExecuteScalar());
                    }

                    // Solo marcar como offline si no hay más sesiones activas
                    if (sesionesActivas == 0)
                    {
                        string queryActualizarUsuario = @"
                            UPDATE Usuario 
                            SET EnLinea = 0, SesionActiva = NULL 
                            WHERE ID_Usuario = @UsuarioID";

                        using (MySqlCommand comando = new MySqlCommand(queryActualizarUsuario, conexion))
                        {
                            comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                            comando.ExecuteNonQuery();
                        }
                    }

                    // 3. Registrar auditoría de logout
                    RegistrarAuditoriaLogin(usuarioID, "Logout", true, "Cierre de sesión normal");

                    System.Diagnostics.Debug.WriteLine($"Sesión cerrada - UsuarioID: {usuarioID}, SessionID: {sessionID}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al cerrar sesión en BD: {ex.Message}");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblUsuarioError.Visible = false;
            lblClaveError.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MostrarErrorUsuario("Por favor ingrese su nombre de usuario");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MostrarErrorClave("Por favor ingrese su contraseña");
                return;
            }

            if (txtClave.Text.Length < 6)
            {
                MostrarErrorClave("La contraseña debe tener al menos 6 caracteres");
                return;
            }

            if (AutenticarUsuario(txtUsuario.Text.Trim(), txtClave.Text))
            {
                Response.Redirect("Default.aspx", false);
            }
            else
            {
                MostrarErrorClave("Usuario o contraseña incorrectos");
            }
        }

        private bool AutenticarUsuario(string nombreUsuario, string clave)
        {
            bool autenticado = false;

            using (MySqlConnection conexion = new MySqlConnection(Conexion.CadenaConexion))
            {
                try
                {
                    conexion.Open();

                    string query = @"
                        SELECT 
                            u.ID_Usuario,
                            u.Nombres,
                            u.Apellidos,
                            u.Correo,
                            u.Rol,
                            u.EnLinea,
                            i.Clave,
                            i.Estado
                        FROM InicioSesion i
                        INNER JOIN Usuario u ON i.ID_Usuario = u.ID_Usuario
                        WHERE i.NombreUsuario = @NombreUsuario 
                        AND i.Estado = 1 
                        AND u.Estado = 1";

                    using (MySqlCommand comando = new MySqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string claveHash = reader["Clave"].ToString();
                                bool enLinea = Convert.ToBoolean(reader["EnLinea"]);

                                if (VerificarClave(clave, claveHash))
                                {
                                    int usuarioID = Convert.ToInt32(reader["ID_Usuario"]);

                                    // Registrar sesión activa
                                    if (RegistrarSesionActiva(usuarioID))
                                    {
                                        Session["UsuarioID"] = reader["ID_Usuario"].ToString();
                                        Session["NombreUsuario"] = nombreUsuario;
                                        Session["Nombres"] = reader["Nombres"].ToString();
                                        Session["Apellidos"] = reader["Apellidos"].ToString();
                                        Session["Correo"] = reader["Correo"].ToString();
                                        Session["Rol"] = reader["Rol"].ToString();
                                        Session["SessionID"] = Session.SessionID;

                                        FormsAuthentication.SetAuthCookie(nombreUsuario, false);

                                        RegistrarAuditoriaLogin(usuarioID, "Login", true, "Inicio de sesión exitoso");
                                        autenticado = true;
                                    }
                                }
                                else
                                {
                                    int usuarioID = Convert.ToInt32(reader["ID_Usuario"]);
                                    RegistrarAuditoriaLogin(usuarioID, "Intento_Fallido", false, "Contraseña incorrecta");
                                    MostrarErrorClave("Usuario o contraseña incorrectos");
                                }
                            }
                            else
                            {
                                RegistrarAuditoriaLogin(0, "Intento_Fallido", false, "Usuario no encontrado: " + nombreUsuario);
                                MostrarErrorClave("Usuario o contraseña incorrectos");
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error de base de datos: {ex.Message}");
                    MostrarErrorClave("Error del sistema. Por favor intente más tarde.");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error general: {ex.Message}");
                    MostrarErrorClave("Error del sistema. Por favor intente más tarde.");
                }
            }

            return autenticado;
        }

        private bool RegistrarSesionActiva(int usuarioID)
        {
            using (MySqlConnection conexion = new MySqlConnection(Conexion.CadenaConexion))
            {
                try
                {
                    conexion.Open();

                    // 1. Primero cerrar cualquier sesión previa del mismo SessionID
                    string queryCerrarPrevias = @"
                        UPDATE SesionUsuario 
                        SET Estado = 'Cerrada', FechaFin = NOW() 
                        WHERE SessionID = @SessionID AND Estado = 'Activa'";

                    using (MySqlCommand comando = new MySqlCommand(queryCerrarPrevias, conexion))
                    {
                        comando.Parameters.AddWithValue("@SessionID", Session.SessionID);
                        comando.ExecuteNonQuery();
                    }

                    // 2. Registrar nueva sesión
                    string querySesion = @"
                        INSERT INTO SesionUsuario (ID_Usuario, SessionID, DireccionIP, UserAgent, Estado) 
                        VALUES (@UsuarioID, @SessionID, @DireccionIP, @UserAgent, 'Activa')";

                    using (MySqlCommand comando = new MySqlCommand(querySesion, conexion))
                    {
                        comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                        comando.Parameters.AddWithValue("@SessionID", Session.SessionID);
                        comando.Parameters.AddWithValue("@DireccionIP", ObtenerDireccionIP());
                        comando.Parameters.AddWithValue("@UserAgent", Request.UserAgent ?? "Desconocido");
                        comando.ExecuteNonQuery();
                    }

                    // 3. Actualizar estado del usuario
                    string queryUsuario = @"
                        UPDATE Usuario 
                        SET EnLinea = 1, 
                            UltimaConexion = NOW(),
                            SesionActiva = @SessionID
                        WHERE ID_Usuario = @UsuarioID";

                    using (MySqlCommand comando = new MySqlCommand(queryUsuario, conexion))
                    {
                        comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                        comando.Parameters.AddWithValue("@SessionID", Session.SessionID);
                        comando.ExecuteNonQuery();
                    }

                    System.Diagnostics.Debug.WriteLine($"Sesión activa registrada - UsuarioID: {usuarioID}, SessionID: {Session.SessionID}");
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al registrar sesión: {ex.Message}");
                    return false;
                }
            }
        }

        private void RegistrarAuditoriaLogin(int usuarioID, string accion, bool exitoso, string descripcion)
        {
            using (MySqlConnection conexion = new MySqlConnection(Conexion.CadenaConexion))
            {
                try
                {
                    conexion.Open();

                    string query = @"
                        INSERT INTO AuditoriaLogin (ID_Usuario, DireccionIP, Accion, Exitoso, Descripcion) 
                        VALUES (@UsuarioID, @DireccionIP, @Accion, @Exitoso, @Descripcion)";

                    using (MySqlCommand comando = new MySqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                        comando.Parameters.AddWithValue("@DireccionIP", ObtenerDireccionIP());
                        comando.Parameters.AddWithValue("@Accion", accion);
                        comando.Parameters.AddWithValue("@Exitoso", exitoso);
                        comando.Parameters.AddWithValue("@Descripcion", descripcion);
                        comando.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al registrar auditoría: {ex.Message}");
                }
            }
        }

        private bool VerificarClave(string claveIngresada, string claveAlmacenada)
        {
            return claveIngresada == claveAlmacenada;
        }

        private string ObtenerDireccionIP()
        {
            string ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            return ip ?? "Desconocida";
        }

        private void MostrarErrorUsuario(string mensaje)
        {
            lblUsuarioError.Text = mensaje;
            lblUsuarioError.Visible = true;
            txtUsuario.Focus();
        }

        private void MostrarErrorClave(string mensaje)
        {
            lblClaveError.Text = mensaje;
            lblClaveError.Visible = true;
            txtClave.Focus();
        }
        protected void btnCatalogo_Click(object sender, EventArgs e)
        {
            // Redirigir al catálogo público de clientes
            Response.Redirect("/Formularios/CatalogoCliente.aspx");
        }
        protected void lnkBack_Click(object sender, EventArgs e)
        {
            // Redirigir al catálogo de clientes
            Response.Redirect("/formularios/CatalogoCliente.aspx");
        }
    }
}