using System;
using System.Data;
using System.Web;
using System.Web.Security;
using MySql.Data.MySqlClient;
using Optica.Clases;

namespace Optica
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarInformacionUsuario();
                ActualizarEstadoUsuario();
            }
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            // Limpiar sesiones huérfanas (ejecutar ocasionalmente)
            if (new Random().Next(1, 5) == 1) // 25% de probabilidad
            {
                LimpiarSesionesHuerfanas();
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            CerrarSesionUsuario();
        }

        private void CargarInformacionUsuario()
        {
            if (Session["UsuarioID"] != null)
            {
                int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

                using (MySqlConnection conexion = new MySqlConnection(Conexion.CadenaConexion))
                {
                    try
                    {
                        conexion.Open();
                        string query = @"
                        SELECT 
                            u.Nombres, 
                            u.Apellidos, 
                            u.Rol,
                            u.EnLinea,
                            u.UltimaConexion
                        FROM Usuario u 
                        WHERE u.ID_Usuario = @UsuarioID";

                        using (MySqlCommand comando = new MySqlCommand(query, conexion))
                        {
                            comando.Parameters.AddWithValue("@UsuarioID", usuarioID);

                            using (MySqlDataReader reader = comando.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Actualizar controles del master page
                                    string nombreCompleto = $"{reader["Nombres"]} {reader["Apellidos"]}";
                                    string rol = reader["Rol"].ToString();
                                    bool enLinea = Convert.ToBoolean(reader["EnLinea"]);
                                    DateTime ultimaConexion = reader["UltimaConexion"] != DBNull.Value ?
                                        Convert.ToDateTime(reader["UltimaConexion"]) : DateTime.Now;

                                    // Actualizar la interfaz de usuario
                                    ActualizarInterfazUsuario(nombreCompleto, rol, enLinea, ultimaConexion);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error al cargar información del usuario: {ex.Message}");
                    }
                }
            }
        }

        private void ActualizarInterfazUsuario(string nombreCompleto, string rol, bool enLinea, DateTime ultimaConexion)
        {
            // Buscar los controles en el master page
            var userInfo = FindControl("userInfo") as System.Web.UI.HtmlControls.HtmlGenericControl;

            if (userInfo != null)
            {
                var userName = userInfo.FindControl("userName") as System.Web.UI.HtmlControls.HtmlGenericControl;
                var userRole = userInfo.FindControl("userRole") as System.Web.UI.HtmlControls.HtmlGenericControl;
                var userStatus = userInfo.FindControl("userStatus") as System.Web.UI.HtmlControls.HtmlGenericControl;

                if (userName != null) userName.InnerText = nombreCompleto;
                if (userRole != null) userRole.InnerText = rol;
                if (userStatus != null)
                {
                    userStatus.InnerText = enLinea ? "En línea" : "Desconectado";
                    userStatus.Attributes["class"] = enLinea ? "user-status online" : "user-status offline";
                }
            }
        }

        private void ActualizarEstadoUsuario()
        {
            if (Session["UsuarioID"] != null)
            {
                int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

                using (MySqlConnection conexion = new MySqlConnection(Conexion.CadenaConexion))
                {
                    try
                    {
                        conexion.Open();
                        string query = @"UPDATE Usuario SET UltimaConexion = NOW() WHERE ID_Usuario = @UsuarioID";

                        using (MySqlCommand comando = new MySqlCommand(query, conexion))
                        {
                            comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                            comando.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error al actualizar estado: {ex.Message}");
                    }
                }
            }
        }

        private void CerrarSesionUsuario()
        {
            if (Session["UsuarioID"] != null)
            {
                int usuarioID = Convert.ToInt32(Session["UsuarioID"]);
                string sessionID = Session.SessionID;

                System.Diagnostics.Debug.WriteLine($"Cerrando sesión - UsuarioID: {usuarioID}, SessionID: {sessionID}");

                // Registrar cierre de sesión en la base de datos
                using (MySqlConnection conexion = new MySqlConnection(Conexion.CadenaConexion))
                {
                    try
                    {
                        conexion.Open();

                        // 1. Cerrar la sesión específica
                        string querySesion = @"
                UPDATE SesionUsuario 
                SET Estado = 'Cerrada', FechaFin = NOW() 
                WHERE ID_Usuario = @UsuarioID AND SessionID = @SessionID";

                        using (MySqlCommand comando = new MySqlCommand(querySesion, conexion))
                        {
                            comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                            comando.Parameters.AddWithValue("@SessionID", sessionID);
                            int filasAfectadas = comando.ExecuteNonQuery();
                            System.Diagnostics.Debug.WriteLine($"Sesiones cerradas: {filasAfectadas}");
                        }

                        // 2. Verificar si el usuario tiene otras sesiones activas
                        string querySesionesActivas = @"
                SELECT COUNT(*) FROM SesionUsuario 
                WHERE ID_Usuario = @UsuarioID AND Estado = 'Activa'";

                        int sesionesActivas = 0;
                        using (MySqlCommand comando = new MySqlCommand(querySesionesActivas, conexion))
                        {
                            comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                            sesionesActivas = Convert.ToInt32(comando.ExecuteScalar());
                        }

                        System.Diagnostics.Debug.WriteLine($"Sesiones activas restantes: {sesionesActivas}");

                        // 3. Actualizar estado del usuario solo si no hay más sesiones activas
                        string queryUsuario = @"
                UPDATE Usuario 
                SET EnLinea = @EnLinea 
                WHERE ID_Usuario = @UsuarioID";

                        using (MySqlCommand comando = new MySqlCommand(queryUsuario, conexion))
                        {
                            comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                            comando.Parameters.AddWithValue("@EnLinea", sesionesActivas > 0 ? 1 : 0);
                            comando.ExecuteNonQuery();
                        }

                        // 4. Registrar en auditoría
                        string queryAuditoria = @"
                INSERT INTO AuditoriaLogin (ID_Usuario, DireccionIP, Accion, Exitoso, Descripcion) 
                VALUES (@UsuarioID, @DireccionIP, 'Logout', 1, 'Cierre de sesión manual')";

                        using (MySqlCommand comando = new MySqlCommand(queryAuditoria, conexion))
                        {
                            comando.Parameters.AddWithValue("@UsuarioID", usuarioID);
                            comando.Parameters.AddWithValue("@DireccionIP", ObtenerDireccionIP());
                            comando.ExecuteNonQuery();
                        }

                        System.Diagnostics.Debug.WriteLine("Cierre de sesión registrado en BD");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error al cerrar sesión en BD: {ex.Message}");
                    }
                }

                // 5. Limpiar la sesión de ASP.NET
                Session.RemoveAll();
                Session.Clear();
                Session.Abandon();

                // 6. Limpiar autenticación
                FormsAuthentication.SignOut();

                // 7. Limpiar cache
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
                Response.Cache.SetNoStore();

                // 8. Redirigir al login
                Response.Redirect("~/Formularios/Login.aspx?logout=1", true);
            }
            else
            {
                Response.Redirect("~/Formularios/Login.aspx?logout=1", true);
            }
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
        // Método para limpiar sesiones que quedaron activas por cierres inesperados
        private void LimpiarSesionesHuerfanas()
        {
            using (MySqlConnection conexion = new MySqlConnection(Conexion.CadenaConexion))
            {
                try
                {
                    conexion.Open();

                    string query = @"
            UPDATE Usuario 
            SET EnLinea = 0, SesionActiva = NULL 
            WHERE UltimaConexion < DATE_SUB(NOW(), INTERVAL 8 HOUR) 
            AND EnLinea = 1";

                    using (MySqlCommand comando = new MySqlCommand(query, conexion))
                    {
                        comando.ExecuteNonQuery();
                    }

                    // También limpiar sesiones muy antiguas
                    string querySesiones = @"
            UPDATE SesionUsuario 
            SET Estado = 'Expirada' 
            WHERE FechaInicio < DATE_SUB(NOW(), INTERVAL 24 HOUR) 
            AND Estado = 'Activa'";

                    using (MySqlCommand comando = new MySqlCommand(querySesiones, conexion))
                    {
                        comando.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error limpiando sesiones huérfanas: {ex.Message}");
                }
            }
        }
    }
}