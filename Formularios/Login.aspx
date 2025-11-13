<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Optica.Formularios.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Login - Óptica</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <style>
    body {
        background: linear-gradient(135deg, #1A1A1A 0%, #2D2D2D 100%);
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        height: 100vh;
        display: flex;
        align-items: center;
        justify-content: center;
        margin: 0;
        position: relative;
        overflow: hidden;
    }
    
    body::before {
        content: '';
        position: absolute;
        top: -50%;
        left: -50%;
        width: 200%;
        height: 200%;
        background: radial-gradient(circle, rgba(212, 175, 55, 0.1) 0%, transparent 70%);
        animation: rotate 20s linear infinite;
    }
    
    @keyframes rotate {
        from { transform: rotate(0deg); }
        to { transform: rotate(360deg); }
    }
    
    .login-container {
        background: rgba(255, 255, 255, 0.95);
        border-radius: 15px;
        box-shadow: 0 15px 35px rgba(0, 0, 0, 0.3);
        padding: 40px;
        width: 100%;
        max-width: 400px;
        animation: fadeIn 0.5s ease-in-out;
        position: relative;
        z-index: 1;
        border: 1px solid #F5D76E;
    }
    
    @keyframes fadeIn {
        from { opacity: 0; transform: translateY(-20px); }
        to { opacity: 1; transform: translateY(0); }
    }
    
    .form-control {
        border-radius: 10px;
        border: 1px solid #ddd;
        padding: 12px 15px;
        font-size: 16px;
        transition: all 0.3s ease;
        background: #FFFFFF;
    }
    
    .form-control:focus {
        border-color: #D4AF37;
        box-shadow: 0 0 0 0.2rem rgba(212, 175, 55, 0.25);
    }
    
    .btn-login {
        background: linear-gradient(135deg, #D4AF37, #F5D76E);
        border: none;
        border-radius: 10px;
        padding: 12px;
        font-size: 16px;
        font-weight: bold;
        color: #1A1A1A;
        width: 100%;
        transition: all 0.3s ease;
        position: relative;
        overflow: hidden;
    }
    
    .btn-login::before {
        content: '';
        position: absolute;
        top: 0;
        left: -100%;
        width: 100%;
        height: 100%;
        background: linear-gradient(90deg, transparent, rgba(255,255,255,0.3), transparent);
        transition: left 0.5s;
    }
    
    .btn-login:hover::before {
        left: 100%;
    }
    
    .btn-login:hover {
        transform: translateY(-2px);
        box-shadow: 0 5px 15px rgba(212, 175, 55, 0.4);
        color: #1A1A1A;
    }
    
    .input-group-text {
        background: transparent;
        border: none;
        color: #D4AF37;
        cursor: pointer;
        transition: all 0.3s ease;
    }
    
    .input-group-text:hover {
        color: #B8860B;
        transform: scale(1.1);
    }
    
    .forgot-password {
        text-align: center;
        margin-top: 20px;
    }
    
    .forgot-password a {
        color: #D4AF37;
        text-decoration: none;
        font-weight: bold;
        transition: all 0.3s ease;
    }
    
    .forgot-password a:hover {
        text-decoration: underline;
        color: #B8860B;
    }
    
    .error-message {
        color: #dc3545;
        font-size: 14px;
        margin-top: 5px;
        text-align: left;
    }
    
    .logo {
        text-align: center;
        margin-bottom: 30px;
    }
    
    .logo i {
        font-size: 50px;
        color: #D4AF37;
        text-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }
    
    .logo h2 {
        color: #1A1A1A;
        margin-top: 15px;
        font-weight: 600;
    }
    
    .form-label {
        color: #4A4A4A;
        font-weight: 500;
        margin-bottom: 8px;
    }
    
    /* Flecha de regreso elegante */
    .back-arrow {
        position: fixed;
        top: 25px;
        left: 25px;
        width: 50px;
        height: 50px;
        background: rgba(212, 175, 55, 0.9);
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        color: #1A1A1A;
        font-size: 20px;
        text-decoration: none;
        box-shadow: 0 4px 15px rgba(212, 175, 55, 0.3);
        transition: all 0.3s ease;
        z-index: 1000;
        border: 2px solid transparent;
        cursor: pointer;
    }
    
    .back-arrow:hover {
        background: #F5D76E;
        transform: translateY(-3px) scale(1.1);
        box-shadow: 0 6px 20px rgba(212, 175, 55, 0.5);
        color: #1A1A1A;
        border-color: #D4AF37;
    }
    
    .back-arrow:active {
        transform: translateY(-1px) scale(1.05);
    }
    
    /* Animación de entrada para la flecha */
    @keyframes slideInLeft {
        from {
            opacity: 0;
            transform: translateX(-30px);
        }
        to {
            opacity: 1;
            transform: translateX(0);
        }
    }
    
    .back-arrow {
        animation: slideInLeft 0.5s ease-out;
    }
</style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Flecha de regreso DENTRO del form -->
        <asp:LinkButton ID="lnkBack" runat="server" CssClass="back-arrow" OnClick="lnkBack_Click" ToolTip="Volver al Catálogo">
            <i class="fas fa-arrow-left"></i>
        </asp:LinkButton>

        <div class="login-container">
            <div class="logo">
                <i class="fas fa-glasses"></i>
                <h2>Iniciar Sesión</h2>
            </div>
            <div class="mb-3">
                <label for="txtUsuario" class="form-label">Nombre de Usuario</label>
                <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Ingrese su usuario" MaxLength="50"></asp:TextBox>
                <asp:Label ID="lblUsuarioError" runat="server" CssClass="error-message" Visible="false"></asp:Label>
            </div>
            <div class="mb-3">
                <label for="txtClave" class="form-label">Contraseña</label>
                <div class="input-group">
                    <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" TextMode="Password" placeholder="Ingrese su contraseña"></asp:TextBox>
                    <span class="input-group-text" id="togglePassword" style="cursor: pointer;">
                        <i class="fas fa-eye" id="eyeIcon"></i>
                    </span>
                </div>
                <asp:Label ID="lblClaveError" runat="server" CssClass="error-message" Visible="false"></asp:Label>
            </div>
            
            <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-login" Text="Iniciar Sesión" OnClick="btnLogin_Click" />
            
            <div class="forgot-password">
                <a href="CambiarContraseña.aspx">¿Olvidaste tu contraseña?</a>
            </div>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        document.getElementById('togglePassword').addEventListener('click', function () {
            const passwordField = document.getElementById('<%= txtClave.ClientID %>');
            const eyeIcon = document.getElementById('eyeIcon');
            if (passwordField.type === 'password') {
                passwordField.type = 'text';
                eyeIcon.classList.remove('fa-eye');
                eyeIcon.classList.add('fa-eye-slash');
            } else {
                passwordField.type = 'password';
                eyeIcon.classList.remove('fa-eye-slash');
                eyeIcon.classList.add('fa-eye');
            }
        });

        function validateInput(input) {
            const regex = /^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ\s]+$/;
            return regex.test(input);
        }

        document.getElementById('<%= txtUsuario.ClientID %>').addEventListener('input', function () {
            const value = this.value;
            if (!validateInput(value)) {
                this.value = value.replace(/[^a-zA-Z0-9áéíóúÁÉÍÓÚñÑ\s]/g, '');
            }
        });
    </script>
</body>
</html>