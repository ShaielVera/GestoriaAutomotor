namespace Desktop
{
    partial class MenuPrincipalView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            iconMenuItem1 = new FontAwesome.Sharp.IconMenuItem();
            iconMenuItem4 = new FontAwesome.Sharp.IconMenuItem();
            SubMenuUsuariosApi = new FontAwesome.Sharp.IconMenuItem();
            SubMenuEmpleadosApi = new FontAwesome.Sharp.IconMenuItem();
            SubMenuVehiculosApi = new FontAwesome.Sharp.IconMenuItem();
            SubMenuTramitesApi = new FontAwesome.Sharp.IconMenuItem();
            SubMenuUsuariosTramitesApi = new FontAwesome.Sharp.IconMenuItem();
            SubMenuTurnosApi = new FontAwesome.Sharp.IconMenuItem();
            SubMenuPagosApi = new FontAwesome.Sharp.IconMenuItem();
            iconMenuItem3 = new FontAwesome.Sharp.IconMenuItem();
            SubMenuListadoUsuarios = new FontAwesome.Sharp.IconMenuItem();
            SubMenuListadoEmpleados = new FontAwesome.Sharp.IconMenuItem();
            SubMenuVehiculosPorUsuario = new FontAwesome.Sharp.IconMenuItem();
            SubMenuTurnosPorEmpleado = new FontAwesome.Sharp.IconMenuItem();
            SubMenuListadoTramites = new FontAwesome.Sharp.IconMenuItem();
            SubMenuUsuariosPorTramite = new FontAwesome.Sharp.IconMenuItem();
            SubMenuListadoPagos = new FontAwesome.Sharp.IconMenuItem();
            SubMenuFichasTramites = new FontAwesome.Sharp.IconMenuItem();
            iconMenuItem2 = new FontAwesome.Sharp.IconMenuItem();
            SubMenuSalirDelSistema = new FontAwesome.Sharp.IconMenuItem();
            barraDeHerramientas = new ToolStrip();
            btnToolUsuarios = new FontAwesome.Sharp.IconToolStripButton();
            btnToolEmpleados = new FontAwesome.Sharp.IconToolStripButton();
            btnToolVehiculos = new FontAwesome.Sharp.IconToolStripButton();
            btnToolTramites = new FontAwesome.Sharp.IconToolStripButton();
            btnToolUsuariosTramites = new FontAwesome.Sharp.IconToolStripButton();
            btnToolTurnos = new FontAwesome.Sharp.IconToolStripButton();
            btnToolPagos = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimir = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimirEmpleados = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimirVehiculos = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimirTramites = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimirUsuariosTramites = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimirTurnos = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimirPagos = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimirFichas = new FontAwesome.Sharp.IconToolStripButton();
            separadorBarra = new ToolStripSeparator();
            menuStrip1.SuspendLayout();
            barraDeHerramientas.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { iconMenuItem1, iconMenuItem4, iconMenuItem3, iconMenuItem2 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(4, 1, 0, 1);
            menuStrip1.Size = new Size(670, 30);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // iconMenuItem1
            // 
            iconMenuItem1.IconChar = FontAwesome.Sharp.IconChar.House;
            iconMenuItem1.IconColor = Color.Black;
            iconMenuItem1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem1.Name = "iconMenuItem1";
            iconMenuItem1.Size = new Size(89, 28);
            iconMenuItem1.Text = "Principal";
            iconMenuItem1.Click += iconMenuItem1_Click;
            // 
            // iconMenuItem4
            // 
            iconMenuItem4.DropDownItems.AddRange(new ToolStripItem[] { SubMenuUsuariosApi, SubMenuEmpleadosApi, SubMenuVehiculosApi, SubMenuTramitesApi, SubMenuUsuariosTramitesApi, SubMenuTurnosApi, SubMenuPagosApi });
            iconMenuItem4.IconChar = FontAwesome.Sharp.IconChar.FolderOpen;
            iconMenuItem4.IconColor = Color.Black;
            iconMenuItem4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem4.Name = "iconMenuItem4";
            iconMenuItem4.Size = new Size(89, 28);
            iconMenuItem4.Text = "Gestión";
            // 
            // SubMenuUsuariosApi
            // 
            SubMenuUsuariosApi.IconChar = FontAwesome.Sharp.IconChar.UserFriends;
            SubMenuUsuariosApi.IconColor = Color.Black;
            SubMenuUsuariosApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuUsuariosApi.Name = "SubMenuUsuariosApi";
            SubMenuUsuariosApi.Size = new Size(238, 22);
            SubMenuUsuariosApi.Text = "Usuarios";
            SubMenuUsuariosApi.Click += SubMenuUsuariosApi_Click;
            // 
            // SubMenuEmpleadosApi
            // 
            SubMenuEmpleadosApi.IconChar = FontAwesome.Sharp.IconChar.UserTie;
            SubMenuEmpleadosApi.IconColor = Color.Black;
            SubMenuEmpleadosApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuEmpleadosApi.Name = "SubMenuEmpleadosApi";
            SubMenuEmpleadosApi.Size = new Size(238, 22);
            SubMenuEmpleadosApi.Text = "Empleados";
            SubMenuEmpleadosApi.Click += SubMenuEmpleadosApi_Click;
            // 
            // SubMenuVehiculosApi
            // 
            SubMenuVehiculosApi.IconChar = FontAwesome.Sharp.IconChar.Car;
            SubMenuVehiculosApi.IconColor = Color.Black;
            SubMenuVehiculosApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuVehiculosApi.Name = "SubMenuVehiculosApi";
            SubMenuVehiculosApi.Size = new Size(238, 22);
            SubMenuVehiculosApi.Text = "Vehículos";
            SubMenuVehiculosApi.Click += SubMenuVehiculosApi_Click;
            // 
            // SubMenuTramitesApi
            // 
            SubMenuTramitesApi.IconChar = FontAwesome.Sharp.IconChar.FileAlt;
            SubMenuTramitesApi.IconColor = Color.Black;
            SubMenuTramitesApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuTramitesApi.Name = "SubMenuTramitesApi";
            SubMenuTramitesApi.Size = new Size(238, 22);
            SubMenuTramitesApi.Text = "Trámites";
            SubMenuTramitesApi.Click += SubMenuTramitesApi_Click;
            // 
            // SubMenuUsuariosTramitesApi
            // 
            SubMenuUsuariosTramitesApi.IconChar = FontAwesome.Sharp.IconChar.Users;
            SubMenuUsuariosTramitesApi.IconColor = Color.Black;
            SubMenuUsuariosTramitesApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuUsuariosTramitesApi.Name = "SubMenuUsuariosTramitesApi";
            SubMenuUsuariosTramitesApi.Size = new Size(238, 22);
            SubMenuUsuariosTramitesApi.Text = "Participantes de trámites";
            SubMenuUsuariosTramitesApi.Click += SubMenuUsuariosTramitesApi_Click;
            // 
            // SubMenuTurnosApi
            // 
            SubMenuTurnosApi.IconChar = FontAwesome.Sharp.IconChar.CalendarAlt;
            SubMenuTurnosApi.IconColor = Color.Black;
            SubMenuTurnosApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuTurnosApi.Name = "SubMenuTurnosApi";
            SubMenuTurnosApi.Size = new Size(238, 22);
            SubMenuTurnosApi.Text = "Turnos";
            SubMenuTurnosApi.Click += SubMenuTurnosApi_Click;
            // 
            // SubMenuPagosApi
            // 
            SubMenuPagosApi.IconChar = FontAwesome.Sharp.IconChar.MoneyBill;
            SubMenuPagosApi.IconColor = Color.Black;
            SubMenuPagosApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuPagosApi.Name = "SubMenuPagosApi";
            SubMenuPagosApi.Size = new Size(238, 22);
            SubMenuPagosApi.Text = "Pagos";
            SubMenuPagosApi.Click += SubMenuPagosApi_Click;
            // 
            // iconMenuItem3
            // 
            iconMenuItem3.DropDownItems.AddRange(new ToolStripItem[] { SubMenuListadoUsuarios, SubMenuListadoEmpleados, SubMenuVehiculosPorUsuario, SubMenuTurnosPorEmpleado, SubMenuListadoTramites, SubMenuUsuariosPorTramite, SubMenuListadoPagos, SubMenuFichasTramites });
            iconMenuItem3.IconChar = FontAwesome.Sharp.IconChar.Print;
            iconMenuItem3.IconColor = Color.Black;
            iconMenuItem3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem3.Name = "iconMenuItem3";
            iconMenuItem3.Size = new Size(89, 28);
            iconMenuItem3.Text = "Listados";
            // 
            // SubMenuListadoUsuarios
            // 
            SubMenuListadoUsuarios.IconChar = FontAwesome.Sharp.IconChar.UserFriends;
            SubMenuListadoUsuarios.IconColor = Color.Black;
            SubMenuListadoUsuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuListadoUsuarios.Name = "SubMenuListadoUsuarios";
            SubMenuListadoUsuarios.Size = new Size(258, 30);
            SubMenuListadoUsuarios.Text = "Listado de usuarios";
            SubMenuListadoUsuarios.Click += SubMenuListadoUsuarios_Click;
            // 
            // SubMenuListadoEmpleados
            // 
            SubMenuListadoEmpleados.IconChar = FontAwesome.Sharp.IconChar.UserTie;
            SubMenuListadoEmpleados.IconColor = Color.Black;
            SubMenuListadoEmpleados.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuListadoEmpleados.Name = "SubMenuListadoEmpleados";
            SubMenuListadoEmpleados.Size = new Size(258, 30);
            SubMenuListadoEmpleados.Text = "Listado de empleados";
            SubMenuListadoEmpleados.Click += SubMenuListadoEmpleados_Click;
            // 
            // SubMenuVehiculosPorUsuario
            // 
            SubMenuVehiculosPorUsuario.IconChar = FontAwesome.Sharp.IconChar.Car;
            SubMenuVehiculosPorUsuario.IconColor = Color.Black;
            SubMenuVehiculosPorUsuario.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuVehiculosPorUsuario.Name = "SubMenuVehiculosPorUsuario";
            SubMenuVehiculosPorUsuario.Size = new Size(258, 30);
            SubMenuVehiculosPorUsuario.Text = "Vehículos agrupados por Usuario";
            SubMenuVehiculosPorUsuario.Click += SubMenuVehiculosPorUsuario_Click;
            // 
            // SubMenuTurnosPorEmpleado
            // 
            SubMenuTurnosPorEmpleado.IconChar = FontAwesome.Sharp.IconChar.CalendarAlt;
            SubMenuTurnosPorEmpleado.IconColor = Color.Black;
            SubMenuTurnosPorEmpleado.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuTurnosPorEmpleado.Name = "SubMenuTurnosPorEmpleado";
            SubMenuTurnosPorEmpleado.Size = new Size(258, 30);
            SubMenuTurnosPorEmpleado.Text = "Turnos agrupados por Empleado";
            SubMenuTurnosPorEmpleado.Click += SubMenuTurnosPorEmpleado_Click;
            // 
            // SubMenuListadoTramites
            // 
            SubMenuListadoTramites.IconChar = FontAwesome.Sharp.IconChar.FileAlt;
            SubMenuListadoTramites.IconColor = Color.Black;
            SubMenuListadoTramites.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuListadoTramites.Name = "SubMenuListadoTramites";
            SubMenuListadoTramites.Size = new Size(258, 30);
            SubMenuListadoTramites.Text = "Listado de trámites";
            SubMenuListadoTramites.Click += SubMenuListadoTramites_Click;
            // 
            // SubMenuUsuariosPorTramite
            // 
            SubMenuUsuariosPorTramite.IconChar = FontAwesome.Sharp.IconChar.Users;
            SubMenuUsuariosPorTramite.IconColor = Color.Black;
            SubMenuUsuariosPorTramite.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuUsuariosPorTramite.Name = "SubMenuUsuariosPorTramite";
            SubMenuUsuariosPorTramite.Size = new Size(258, 30);
            SubMenuUsuariosPorTramite.Text = "Participantes por trámite";
            SubMenuUsuariosPorTramite.Click += SubMenuUsuariosPorTramite_Click;
            // 
            // SubMenuListadoPagos
            // 
            SubMenuListadoPagos.IconChar = FontAwesome.Sharp.IconChar.MoneyBill;
            SubMenuListadoPagos.IconColor = Color.Black;
            SubMenuListadoPagos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuListadoPagos.Name = "SubMenuListadoPagos";
            SubMenuListadoPagos.Size = new Size(258, 30);
            SubMenuListadoPagos.Text = "Listado de pagos";
            SubMenuListadoPagos.Click += SubMenuListadoPagos_Click;
            // 
            // SubMenuFichasTramites
            // 
            SubMenuFichasTramites.IconChar = FontAwesome.Sharp.IconChar.ClipboardList;
            SubMenuFichasTramites.IconColor = Color.Black;
            SubMenuFichasTramites.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuFichasTramites.Name = "SubMenuFichasTramites";
            SubMenuFichasTramites.Size = new Size(258, 30);
            SubMenuFichasTramites.Text = "Fichas de trámites";
            SubMenuFichasTramites.Click += SubMenuFichasTramites_Click;
            // 
            // iconMenuItem2
            // 
            iconMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { SubMenuSalirDelSistema });
            iconMenuItem2.IconChar = FontAwesome.Sharp.IconChar.DoorClosed;
            iconMenuItem2.IconColor = Color.Black;
            iconMenuItem2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem2.Name = "iconMenuItem2";
            iconMenuItem2.Size = new Size(65, 28);
            iconMenuItem2.Text = "Salir";
            // 
            // SubMenuSalirDelSistema
            // 
            SubMenuSalirDelSistema.IconChar = FontAwesome.Sharp.IconChar.DoorOpen;
            SubMenuSalirDelSistema.IconColor = Color.Black;
            SubMenuSalirDelSistema.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuSalirDelSistema.Name = "SubMenuSalirDelSistema";
            SubMenuSalirDelSistema.Size = new Size(158, 22);
            SubMenuSalirDelSistema.Text = "Salir del sistema";
            SubMenuSalirDelSistema.Click += SubMenuSalirDelSistema_Click;
            // 
            // barraDeHerramientas
            // 
            barraDeHerramientas.Items.AddRange(new ToolStripItem[] { btnToolUsuarios, btnToolEmpleados, btnToolVehiculos, btnToolTramites, btnToolUsuariosTramites, btnToolTurnos, btnToolPagos, separadorBarra, btnToolImprimir, btnToolImprimirEmpleados, btnToolImprimirVehiculos, btnToolImprimirTramites, btnToolImprimirUsuariosTramites, btnToolImprimirTurnos, btnToolImprimirPagos, btnToolImprimirFichas });
            barraDeHerramientas.Location = new Point(0, 30);
            barraDeHerramientas.Name = "barraDeHerramientas";
            barraDeHerramientas.Size = new Size(670, 47);
            barraDeHerramientas.TabIndex = 3;
            barraDeHerramientas.Text = "toolStrip1";
            // 
            // btnToolUsuarios
            // 
            btnToolUsuarios.IconChar = FontAwesome.Sharp.IconChar.User;
            btnToolUsuarios.IconColor = Color.Black;
            btnToolUsuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolUsuarios.IconSize = 25;
            btnToolUsuarios.ImageScaling = ToolStripItemImageScaling.None;
            btnToolUsuarios.ImageTransparentColor = Color.Magenta;
            btnToolUsuarios.Name = "btnToolUsuarios";
            btnToolUsuarios.Size = new Size(60, 44);
            btnToolUsuarios.Text = "Usuarios";
            btnToolUsuarios.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolUsuarios.Click += btnToolUsuarios_Click;
            // 
            // btnToolEmpleados
            // 
            btnToolEmpleados.IconChar = FontAwesome.Sharp.IconChar.UserTie;
            btnToolEmpleados.IconColor = Color.Black;
            btnToolEmpleados.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolEmpleados.IconSize = 25;
            btnToolEmpleados.ImageScaling = ToolStripItemImageScaling.None;
            btnToolEmpleados.ImageTransparentColor = Color.Magenta;
            btnToolEmpleados.Name = "btnToolEmpleados";
            btnToolEmpleados.Size = new Size(66, 44);
            btnToolEmpleados.Text = "Empleados";
            btnToolEmpleados.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolEmpleados.Click += btnToolEmpleados_Click;
            // 
            // btnToolVehiculos
            // 
            btnToolVehiculos.IconChar = FontAwesome.Sharp.IconChar.Car;
            btnToolVehiculos.IconColor = Color.Black;
            btnToolVehiculos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolVehiculos.IconSize = 25;
            btnToolVehiculos.ImageScaling = ToolStripItemImageScaling.None;
            btnToolVehiculos.ImageTransparentColor = Color.Magenta;
            btnToolVehiculos.Name = "btnToolVehiculos";
            btnToolVehiculos.Size = new Size(60, 44);
            btnToolVehiculos.Text = "Vehículos";
            btnToolVehiculos.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolVehiculos.Click += btnToolVehiculos_Click;
            // 
            // btnToolTramites
            // 
            btnToolTramites.IconChar = FontAwesome.Sharp.IconChar.FileAlt;
            btnToolTramites.IconColor = Color.Black;
            btnToolTramites.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolTramites.IconSize = 25;
            btnToolTramites.ImageScaling = ToolStripItemImageScaling.None;
            btnToolTramites.ImageTransparentColor = Color.Magenta;
            btnToolTramites.Name = "btnToolTramites";
            btnToolTramites.Size = new Size(60, 44);
            btnToolTramites.Text = "Trámites";
            btnToolTramites.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolTramites.Click += btnToolTramites_Click;
            // 
            // btnToolUsuariosTramites
            // 
            btnToolUsuariosTramites.IconChar = FontAwesome.Sharp.IconChar.Users;
            btnToolUsuariosTramites.IconColor = Color.Black;
            btnToolUsuariosTramites.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolUsuariosTramites.IconSize = 25;
            btnToolUsuariosTramites.ImageScaling = ToolStripItemImageScaling.None;
            btnToolUsuariosTramites.ImageTransparentColor = Color.Magenta;
            btnToolUsuariosTramites.Name = "btnToolUsuariosTramites";
            btnToolUsuariosTramites.Size = new Size(80, 44);
            btnToolUsuariosTramites.Text = "Participantes";
            btnToolUsuariosTramites.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolUsuariosTramites.Click += btnToolUsuariosTramites_Click;
            // 
            // btnToolTurnos
            // 
            btnToolTurnos.IconChar = FontAwesome.Sharp.IconChar.CalendarAlt;
            btnToolTurnos.IconColor = Color.Black;
            btnToolTurnos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolTurnos.IconSize = 25;
            btnToolTurnos.ImageScaling = ToolStripItemImageScaling.None;
            btnToolTurnos.ImageTransparentColor = Color.Magenta;
            btnToolTurnos.Name = "btnToolTurnos";
            btnToolTurnos.Size = new Size(60, 44);
            btnToolTurnos.Text = "Turnos";
            btnToolTurnos.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolTurnos.Click += btnToolTurnos_Click;
            // 
            // btnToolPagos
            // 
            btnToolPagos.IconChar = FontAwesome.Sharp.IconChar.MoneyBill;
            btnToolPagos.IconColor = Color.Black;
            btnToolPagos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolPagos.IconSize = 25;
            btnToolPagos.ImageScaling = ToolStripItemImageScaling.None;
            btnToolPagos.ImageTransparentColor = Color.Magenta;
            btnToolPagos.Name = "btnToolPagos";
            btnToolPagos.Size = new Size(60, 44);
            btnToolPagos.Text = "Pagos";
            btnToolPagos.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolPagos.Click += btnToolPagos_Click;
            // 
            // btnToolImprimir
            // 
            btnToolImprimir.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimir.IconColor = Color.Black;
            btnToolImprimir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimir.IconSize = 25;
            btnToolImprimir.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimir.ImageTransparentColor = Color.Magenta;
            btnToolImprimir.Name = "btnToolImprimir";
            btnToolImprimir.Size = new Size(100, 44);
            btnToolImprimir.Text = "Imprimir usuarios";
            btnToolImprimir.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimir.Click += btnToolImprimir_Click;
            // 
            // btnToolImprimirEmpleados
            // 
            btnToolImprimirEmpleados.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimirEmpleados.IconColor = Color.Black;
            btnToolImprimirEmpleados.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimirEmpleados.IconSize = 25;
            btnToolImprimirEmpleados.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimirEmpleados.ImageTransparentColor = Color.Magenta;
            btnToolImprimirEmpleados.Name = "btnToolImprimirEmpleados";
            btnToolImprimirEmpleados.Size = new Size(110, 44);
            btnToolImprimirEmpleados.Text = "Imprimir empleados";
            btnToolImprimirEmpleados.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimirEmpleados.Click += btnToolImprimirEmpleados_Click;
            // 
            // btnToolImprimirVehiculos
            // 
            btnToolImprimirVehiculos.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimirVehiculos.IconColor = Color.Black;
            btnToolImprimirVehiculos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimirVehiculos.IconSize = 25;
            btnToolImprimirVehiculos.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimirVehiculos.ImageTransparentColor = Color.Magenta;
            btnToolImprimirVehiculos.Name = "btnToolImprimirVehiculos";
            btnToolImprimirVehiculos.Size = new Size(105, 44);
            btnToolImprimirVehiculos.Text = "Imprimir vehículos";
            btnToolImprimirVehiculos.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimirVehiculos.Click += btnToolImprimirVehiculos_Click;
            // 
            // btnToolImprimirTramites
            // 
            btnToolImprimirTramites.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimirTramites.IconColor = Color.Black;
            btnToolImprimirTramites.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimirTramites.IconSize = 25;
            btnToolImprimirTramites.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimirTramites.ImageTransparentColor = Color.Magenta;
            btnToolImprimirTramites.Name = "btnToolImprimirTramites";
            btnToolImprimirTramites.Size = new Size(100, 44);
            btnToolImprimirTramites.Text = "Imprimir trámites";
            btnToolImprimirTramites.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimirTramites.Click += btnToolImprimirTramites_Click;
            // 
            // btnToolImprimirUsuariosTramites
            // 
            btnToolImprimirUsuariosTramites.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimirUsuariosTramites.IconColor = Color.Black;
            btnToolImprimirUsuariosTramites.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimirUsuariosTramites.IconSize = 25;
            btnToolImprimirUsuariosTramites.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimirUsuariosTramites.ImageTransparentColor = Color.Magenta;
            btnToolImprimirUsuariosTramites.Name = "btnToolImprimirUsuariosTramites";
            btnToolImprimirUsuariosTramites.Size = new Size(125, 44);
            btnToolImprimirUsuariosTramites.Text = "Imprimir participantes";
            btnToolImprimirUsuariosTramites.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimirUsuariosTramites.Click += btnToolImprimirUsuariosTramites_Click;
            // 
            // btnToolImprimirTurnos
            // 
            btnToolImprimirTurnos.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimirTurnos.IconColor = Color.Black;
            btnToolImprimirTurnos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimirTurnos.IconSize = 25;
            btnToolImprimirTurnos.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimirTurnos.ImageTransparentColor = Color.Magenta;
            btnToolImprimirTurnos.Name = "btnToolImprimirTurnos";
            btnToolImprimirTurnos.Size = new Size(90, 44);
            btnToolImprimirTurnos.Text = "Imprimir turnos";
            btnToolImprimirTurnos.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimirTurnos.Click += btnToolImprimirTurnos_Click;
            // 
            // btnToolImprimirPagos
            // 
            btnToolImprimirPagos.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimirPagos.IconColor = Color.Black;
            btnToolImprimirPagos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimirPagos.IconSize = 25;
            btnToolImprimirPagos.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimirPagos.ImageTransparentColor = Color.Magenta;
            btnToolImprimirPagos.Name = "btnToolImprimirPagos";
            btnToolImprimirPagos.Size = new Size(90, 44);
            btnToolImprimirPagos.Text = "Imprimir pagos";
            btnToolImprimirPagos.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimirPagos.Click += btnToolImprimirPagos_Click;
            // 
            // btnToolImprimirFichas
            // 
            btnToolImprimirFichas.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimirFichas.IconColor = Color.Black;
            btnToolImprimirFichas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimirFichas.IconSize = 25;
            btnToolImprimirFichas.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimirFichas.ImageTransparentColor = Color.Magenta;
            btnToolImprimirFichas.Name = "btnToolImprimirFichas";
            btnToolImprimirFichas.Size = new Size(90, 44);
            btnToolImprimirFichas.Text = "Imprimir fichas";
            btnToolImprimirFichas.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimirFichas.Click += btnToolImprimirFichas_Click;
            // 
            // separadorBarra
            // 
            separadorBarra.Name = "separadorBarra";
            separadorBarra.Size = new Size(6, 47);
            // 
            // MenuPrincipalView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(670, 319);
            Controls.Add(barraDeHerramientas);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "MenuPrincipalView";
            Text = "Gestoría del Automotor Vera";
            WindowState = FormWindowState.Maximized;
            FormClosing += MenuPrincipalView_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            barraDeHerramientas.ResumeLayout(false);
            barraDeHerramientas.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem1;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem2;
        private FontAwesome.Sharp.IconMenuItem SubMenuSalirDelSistema;
        private FontAwesome.Sharp.IconMenuItem SubMenuUsuariosApi;
        private FontAwesome.Sharp.IconMenuItem SubMenuEmpleadosApi;
        private FontAwesome.Sharp.IconMenuItem SubMenuVehiculosApi;
        private FontAwesome.Sharp.IconMenuItem SubMenuTramitesApi;
        private FontAwesome.Sharp.IconMenuItem SubMenuUsuariosTramitesApi;
        private FontAwesome.Sharp.IconMenuItem SubMenuTurnosApi;
        private FontAwesome.Sharp.IconMenuItem SubMenuPagosApi;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem3;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem4;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoUsuarios;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoEmpleados;
        private FontAwesome.Sharp.IconMenuItem SubMenuVehiculosPorUsuario;
        private FontAwesome.Sharp.IconMenuItem SubMenuTurnosPorEmpleado;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoTramites;
        private FontAwesome.Sharp.IconMenuItem SubMenuUsuariosPorTramite;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoPagos;
        private FontAwesome.Sharp.IconMenuItem SubMenuFichasTramites;
        private ToolStrip barraDeHerramientas;
        private FontAwesome.Sharp.IconToolStripButton btnToolUsuarios;
        private FontAwesome.Sharp.IconToolStripButton btnToolEmpleados;
        private FontAwesome.Sharp.IconToolStripButton btnToolVehiculos;
        private FontAwesome.Sharp.IconToolStripButton btnToolTramites;
        private FontAwesome.Sharp.IconToolStripButton btnToolUsuariosTramites;
        private FontAwesome.Sharp.IconToolStripButton btnToolTurnos;
        private FontAwesome.Sharp.IconToolStripButton btnToolPagos;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimir;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimirEmpleados;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimirVehiculos;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimirTramites;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimirUsuariosTramites;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimirTurnos;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimirPagos;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimirFichas;
        private ToolStripSeparator separadorBarra;
    }
}