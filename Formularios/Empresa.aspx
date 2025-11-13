<%@ Page Title="Gestión de Empresas" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Empresa.aspx.cs" Inherits="Optica.Formularios.Empresa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css" rel="stylesheet" />

    <style>
        :root {
            --primary: #4361ee;
            --primary-dark: #3a56d4;
            --secondary: #7209b7;
            --success: #4cc9f0;
            --warning: #f72585;
            --light: #f8f9fa;
            --dark: #212529;
            --gray: #6c757d;
            --gray-light: #e9ecef;
            --border-radius: 12px;
            --box-shadow: 0 10px 30px rgba(0, 0, 0, 0.08);
            --transition: all 0.3s ease;
        }

        * {
            box-sizing: border-box;
        }

        body {
            background-color: #f5f7fb;
            color: var(--dark);
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            line-height: 1.6;
        }

        .dashboard-cards {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 24px;
            margin-bottom: 30px;
        }

        .card {
            background: white;
            border-radius: var(--border-radius);
            padding: 25px;
            box-shadow: var(--box-shadow);
            text-align: center;
            border-top: 4px solid var(--primary);
            transition: var(--transition);
            position: relative;
            overflow: hidden;
        }

        .card:hover {
            transform: translateY(-5px);
            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.1);
        }

        .card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 4px;
            background: linear-gradient(90deg, var(--primary), var(--secondary));
        }

        .card-total::before {
            background: linear-gradient(90deg, #4361ee, #4cc9f0);
        }

        .card-active::before {
            background: linear-gradient(90deg, #4cc9f0, #4895ef);
        }

        .card-inactive::before {
            background: linear-gradient(90deg, #f72585, #b5179e);
        }

        .card i {
            font-size: 2.5em;
            margin-bottom: 15px;
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
        }

        .card-number {
            font-size: 2.8em;
            font-weight: 800;
            margin: 10px 0;
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
        }

        .card-label {
            color: var(--gray);
            font-size: 0.95em;
            font-weight: 500;
        }

        .users-grid {
            background: white;
            border-radius: var(--border-radius);
            padding: 30px;
            box-shadow: var(--box-shadow);
            margin-bottom: 30px;
        }

        .grid-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
            flex-wrap: wrap;
            gap: 15px;
        }

        .grid-title {
            font-size: 1.6em;
            font-weight: 700;
            color: var(--dark);
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .grid-title i {
            color: var(--primary);
        }

        .filters {
            display: flex;
            gap: 12px;
            align-items: center;
            flex-wrap: wrap;
        }

        .refresh-btn {
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            color: white;
            border: none;
            border-radius: 8px;
            padding: 10px 20px;
            cursor: pointer;
            display: flex;
            align-items: center;
            gap: 8px;
            font-weight: 600;
            transition: var(--transition);
            box-shadow: 0 4px 12px rgba(67, 97, 238, 0.3);
        }

        .refresh-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 15px rgba(67, 97, 238, 0.4);
        }

        .filter-section {
            background: #f8f9fa;
            padding: 25px;
            border-radius: var(--border-radius);
            margin-bottom: 25px;
            border-left: 4px solid var(--primary);
        }

        .filter-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            align-items: end;
        }

        .form-group {
            margin-bottom: 0;
        }

        .form-label {
            font-weight: 600;
            color: var(--dark);
            margin-bottom: 8px;
            display: block;
            font-size: 0.9em;
        }

        .input, .filter-select {
            width: 100%;
            padding: 12px 15px;
            border: 1.5px solid var(--gray-light);
            border-radius: 8px;
            background: white;
            transition: var(--transition);
            font-size: 0.95em;
        }

        .input:focus, .filter-select:focus {
            outline: none;
            border-color: var(--primary);
            box-shadow: 0 0 0 3px rgba(67, 97, 238, 0.1);
        }

        .input-with-icon {
            position: relative;
        }

        .input-with-icon i {
            position: absolute;
            left: 15px;
            top: 50%;
            transform: translateY(-50%);
            color: var(--gray);
        }

        .input-with-icon .input {
            padding-left: 45px;
        }

        .user-table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            border-radius: var(--border-radius);
            overflow: hidden;
            box-shadow: 0 0 0 1px var(--gray-light);
        }

        .user-table th {
            background: linear-gradient(135deg, var(--primary), var(--primary-dark));
            color: white;
            padding: 16px 15px;
            text-align: left;
            font-weight: 600;
            font-size: 0.95em;
        }

        .user-table td {
            padding: 16px 15px;
            border-bottom: 1px solid var(--gray-light);
            vertical-align: middle;
        }

        .user-table tr:last-child td {
            border-bottom: none;
        }

        .user-table tr:hover {
            background: rgba(67, 97, 238, 0.03);
        }

        .status-badge {
            display: inline-block;
            padding: 6px 12px;
            border-radius: 20px;
            font-size: 0.85em;
            font-weight: 600;
        }

        .status-active {
            background: rgba(76, 201, 240, 0.15);
            color: #0d8abc;
        }

        .status-inactive {
            background: rgba(247, 37, 133, 0.15);
            color: #b5179e;
        }

        .action-buttons {
            display: flex;
            gap: 8px;
            justify-content: center;
        }

        .btn-action {
            background: none;
            border: none;
            color: var(--primary);
            cursor: pointer;
            padding: 8px;
            border-radius: 6px;
            transition: var(--transition);
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .btn-action:hover {
            background: rgba(67, 97, 238, 0.1);
            color: var(--primary-dark);
        }

        .btn-danger {
            background: linear-gradient(135deg, #f72585, #b5179e);
            color: white;
            border: none;
            border-radius: 6px;
            padding: 8px 15px;
            cursor: pointer;
            font-size: 0.85em;
            font-weight: 600;
            transition: var(--transition);
            display: flex;
            align-items: center;
            gap: 5px;
        }

        .btn-danger:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(247, 37, 133, 0.3);
        }

        .btn-success {
            background: linear-gradient(135deg, #4cc9f0, #4895ef);
            color: white;
            border: none;
            border-radius: 6px;
            padding: 8px 15px;
            cursor: pointer;
            font-size: 0.85em;
            font-weight: 600;
            transition: var(--transition);
            display: flex;
            align-items: center;
            gap: 5px;
        }

        .btn-success:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(76, 201, 240, 0.3);
        }

        .img-logo-grid {
            width: 50px;
            height: 50px;
            object-fit: cover;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
        }

        .no-data {
            text-align: center;
            padding: 50px;
            color: var(--gray);
        }

        .no-data i {
            font-size: 3em;
            margin-bottom: 15px;
            color: var(--gray-light);
        }

        .fondo {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.5);
            display: flex;
            justify-content: center;
            align-items: center;
            z-index: 1000;
            backdrop-filter: blur(5px);
        }

        .formulario {
            background: #fff;
            padding: 30px;
            width: 600px;
            max-width: 90%;
            max-height: 90vh;
            overflow-y: auto;
            border-radius: var(--border-radius);
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.2);
            position: relative;
        }

        .formulario h2 {
            margin-top: 0;
            margin-bottom: 25px;
            color: var(--dark);
            font-weight: 700;
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .formulario h2::before {
            content: '';
            display: block;
            width: 5px;
            height: 25px;
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            border-radius: 3px;
        }

        .form-group {
            margin-bottom: 20px;
        }

        .form-label {
            font-weight: 600;
            color: var(--dark);
            margin-bottom: 8px;
            display: block;
        }

        .input-group {
            display: flex;
        }

        .input-group-text {
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            color: white;
            border: 1.5px solid var(--primary);
            padding: 12px 15px;
            border-radius: 8px 0 0 8px;
            font-weight: 600;
        }

        .logo-preview {
            width: 180px;
            height: 180px;
            border: 2px dashed var(--gray-light);
            border-radius: 12px;
            display: flex;
            justify-content: center;
            align-items: center;
            margin: 15px auto;
            overflow: hidden;
            transition: var(--transition);
        }

        .logo-preview:hover {
            border-color: var(--primary);
        }

        .btn, .btnGuardar, .btnCancelar {
            padding: 12px 24px;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            margin-right: 10px;
            font-weight: 600;
            transition: var(--transition);
        }

        .btn {
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            color: white;
            box-shadow: 0 4px 12px rgba(67, 97, 238, 0.3);
        }

        .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 15px rgba(67, 97, 238, 0.4);
        }

        .btnGuardar {
            background: linear-gradient(135deg, #4cc9f0, #4895ef);
            color: white;
            box-shadow: 0 4px 12px rgba(76, 201, 240, 0.3);
        }

        .btnGuardar:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 15px rgba(76, 201, 240, 0.4);
        }

        .btnCancelar {
            background: var(--gray-light);
            color: var(--gray);
            box-shadow: 0 4px 12px rgba(108, 117, 125, 0.2);
        }

        .btnCancelar:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 15px rgba(108, 117, 125, 0.3);
            background: #dee2e6;
        }

        .form-actions {
            display: flex;
            justify-content: flex-end;
            gap: 10px;
            margin-top: 25px;
            padding-top: 20px;
            border-top: 1px solid var(--gray-light);
        }

        @media (max-width: 992px) {
            .dashboard-cards {
                grid-template-columns: repeat(2, 1fr);
            }
            
            .filter-grid {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 768px) {
            .dashboard-cards {
                grid-template-columns: 1fr;
            }
            
            .grid-header {
                flex-direction: column;
                align-items: stretch;
            }
            
            .filters {
                justify-content: center;
            }
            
            .user-table {
                font-size: 0.9em;
            }
            
            .action-buttons {
                flex-direction: column;
                gap: 5px;
            }
            
            .form-actions {
                flex-direction: column;
            }
            
            .btn, .btnGuardar, .btnCancelar {
                width: 100%;
                margin-right: 0;
                margin-bottom: 10px;
            }
        }

        /* Animaciones adicionales */
        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(20px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .card, .users-grid, .formulario {
            animation: fadeIn 0.5s ease-out;
        }

        /* Scroll personalizado */
        .formulario::-webkit-scrollbar {
            width: 8px;
        }

        .formulario::-webkit-scrollbar-track {
            background: #f1f1f1;
            border-radius: 10px;
        }

        .formulario::-webkit-scrollbar-thumb {
            background: var(--primary);
            border-radius: 10px;
        }

        .formulario::-webkit-scrollbar-thumb:hover {
            background: var(--primary-dark);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Estadísticas -->
    <div class="dashboard-cards">
        <div class="card card-total">
            <i class="fas fa-building"></i>
            <div class="card-number"><asp:Literal ID="litTotalEmpresas" runat="server" Text="0" /></div>
            <div class="card-label">Total Empresas</div>
        </div>
        
        <div class="card card-active">
            <i class="fas fa-check-circle"></i>
            <div class="card-number"><asp:Literal ID="litEmpresasActivas" runat="server" Text="0" /></div>
            <div class="card-label">Empresas Activas</div>
        </div>
        
        <div class="card card-inactive">
            <i class="fas fa-pause-circle"></i>
            <div class="card-number"><asp:Literal ID="litEmpresasInactivas" runat="server" Text="0" /></div>
            <div class="card-label">Empresas Inactivas</div>
        </div>
    </div>

    <!-- Card Principal -->
    <div class="users-grid">
        <div class="grid-header">
            <div class="grid-title">
                <i class="fas fa-building"></i> Lista de Empresas
            </div>
            <div class="filters">
                <asp:Button ID="btnNuevo" runat="server" CssClass="refresh-btn" Text="Nueva Empresa" OnClick="btnNuevo_Click" />
            </div>
        </div>

        <!-- Filtros -->
        <div class="filter-section">
            <div class="filter-grid">
                <div class="form-group">
                    <label class="form-label">Búsqueda</label>
                    <div class="input-with-icon">
                        <i class="fas fa-search"></i>
                        <asp:TextBox ID="txtBuscar" runat="server" CssClass="input" 
                            placeholder="Buscar por nombre, RUC, teléfono o correo..." />
                    </div>
                </div>
                <div class="form-group">
                    <label class="form-label">Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="filter-select">
                        <asp:ListItem Value="" Text="Todos los estados" />
                        <asp:ListItem Value="true" Text="Activas" />
                        <asp:ListItem Value="false" Text="Inactivas" />
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label">Ordenar por</label>
                    <asp:DropDownList ID="ddlOrden" runat="server" CssClass="filter-select">
                        <asp:ListItem Value="fecha_desc" Text="Fecha (Más reciente)" />
                        <asp:ListItem Value="fecha_asc" Text="Fecha (Más antigua)" />
                        <asp:ListItem Value="nombre_asc" Text="Nombre (A-Z)" />
                        <asp:ListItem Value="nombre_desc" Text="Nombre (Z-A)" />
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label">Fecha inicio</label>
                    <asp:TextBox ID="txtFechaInicio" runat="server" TextMode="Date" CssClass="input" />
                </div>
                <div class="form-group">
                    <label class="form-label">Fecha fin</label>
                    <asp:TextBox ID="txtFechaFin" runat="server" TextMode="Date" CssClass="input" />
                </div>
                <div class="form-group">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" 
                        CssClass="refresh-btn" OnClick="btnBuscar_Click" />
                </div>
            </div>
        </div>

        <!-- Tabla -->
        <div style="overflow-x: auto;">
            <asp:GridView ID="gvEmpresas" runat="server" AutoGenerateColumns="false" 
                CssClass="user-table" OnRowCommand="gvEmpresas_RowCommand"
                EmptyDataText="No se encontraron empresas" DataKeyNames="ID_Empresa">
                <Columns>
                    <asp:BoundField DataField="ID_Empresa" HeaderText="ID" />
                    <asp:TemplateField HeaderText="Logo">
                        <ItemTemplate>
                            <asp:Image ID="imgLogoEmpresa" runat="server" 
                                ImageUrl='<%# Eval("LogoRuta") %>' 
                                CssClass="img-logo-grid"
                                onerror="this.src='Images/default-logo.png';" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="RUC" HeaderText="RUC" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="FechaRegistro" HeaderText="Fecha Registro" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='status-badge <%# Eval("Estado").ToString() == "True" ? "status-active" : "status-inactive" %>'>
                                <%# Eval("Estado").ToString() == "True" ? "Activa" : "Inactiva" %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <div class="action-buttons">
                                <asp:LinkButton ID="btnEditar" runat="server" CommandName="Editar" 
                                    CommandArgument='<%# Eval("ID_Empresa") %>' CssClass="btn-action"
                                    ToolTip="Editar">
                                    <i class="fas fa-edit"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnCambiarEstado" runat="server" CommandName="CambiarEstado" 
                                    CommandArgument='<%# Eval("ID_Empresa") %>' 
                                    CssClass='<%# Eval("Estado").ToString() == "True" ? "btn-danger" : "btn-success" %>'
                                    ToolTip='<%# Eval("Estado").ToString() == "True" ? "Desactivar" : "Activar" %>'>
                                    <i class='<%# Eval("Estado").ToString() == "True" ? "fas fa-times" : "fas fa-check" %>'></i>
                                    <%# Eval("Estado").ToString() == "True" ? " Desactivar" : " Activar" %>
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- Panel Modal para Empresa -->
    <asp:Panel ID="pnlFormulario" runat="server" CssClass="fondo" Visible="false">
        <div class="formulario">
            <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Registrar Empresa" /></h2>
            
            <asp:HiddenField ID="hfID_Empresa" runat="server" Value="0" />
            
            <div class="form-group">
                <label class="form-label">Nombre *</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="input" MaxLength="100" 
                    placeholder="Ingrese el nombre de la empresa" />
            </div>

            <div class="form-group">
                <label class="form-label">RUC *</label>
                <asp:TextBox ID="txtRUC" runat="server" CssClass="input" MaxLength="16" 
                    placeholder="Ingrese el RUC (10-16 caracteres)" />
            </div>

            <div class="form-group">
                <label class="form-label">Dirección *</label>
                <asp:TextBox ID="txtDireccion" runat="server" CssClass="input" TextMode="MultiLine" 
                    Rows="2" MaxLength="200" placeholder="Ingrese la dirección completa" />
            </div>

            <div class="form-group">
                <label class="form-label">Teléfono *</label>
                <div class="input-group">
                    <span class="input-group-text">505</span>
                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="input" MaxLength="8" 
                        placeholder="xxxxxxx" style="border-radius: 0 8px 8px 0;" />
                </div>
                <small style="color: var(--gray); margin-top: 5px; display: block;">Ingrese 8 dígitos (comenzando con 2, 5, 7 u 8)</small>
            </div>

            <div class="form-group">
                <label class="form-label">Correo *</label>
                <asp:TextBox ID="txtCorreo" runat="server" CssClass="input" MaxLength="100" 
                    TextMode="Email" placeholder="ejemplo@correo.com" />
            </div>

            <div class="form-group">
                <label class="form-label">Logo de la empresa:</label><br />
                <asp:FileUpload ID="fuLogo" runat="server" CssClass="input" />
                
                <!-- Vista previa del logo -->
                <div class="logo-preview">
                    <asp:Image ID="imgLogo" runat="server" Width="150" Height="150" 
                        ImageUrl="~/Images/default-logo.png" 
                        onerror="this.src='Images/default-logo.png';" />
                </div>
                
                <asp:Button ID="btnSubirLogo" runat="server" Text="Subir Logo" CssClass="btn" OnClick="btnSubirLogo_Click" />
            </div>

            <div class="form-actions">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Empresa" CssClass="btnGuardar" 
                    OnClick="btnGuardar_Click" OnClientClick="this.disabled=true; this.value='Guardando...';" 
                    UseSubmitBehavior="false" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btnCancelar" 
                    OnClick="btnCancelar_Click" />
            </div>
        </div>
    </asp:Panel>

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.all.min.js"></script>
    <script>
        function showSuccess(message) {
            Swal.fire({
                icon: 'success',
                title: '¡Éxito!',
                text: message,
                confirmButtonColor: '#4361ee',
                confirmButtonText: 'Aceptar',
                background: '#fff',
                backdrop: 'rgba(67, 97, 238, 0.1)'
            });
        }

        function showError(message) {
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: message,
                confirmButtonColor: '#f72585',
                confirmButtonText: 'Aceptar',
                background: '#fff',
                backdrop: 'rgba(247, 37, 133, 0.1)'
            });
        }

        document.addEventListener('DOMContentLoaded', function () {
            var images = document.querySelectorAll('img');
            images.forEach(function (img) {
                img.onerror = function () {
                    this.src = 'Images/default-logo.png';
                };
            });
        });
    </script>
</asp:Content>