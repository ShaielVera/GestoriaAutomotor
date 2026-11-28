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
            iconMenuItem2 = new FontAwesome.Sharp.IconMenuItem();
            SubMenuSalirDelSistema = new FontAwesome.Sharp.IconMenuItem();
            barraDeHerramientas = new ToolStrip();
            btnToolUsuarios = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimir = new FontAwesome.Sharp.IconToolStripButton();
            menuStrip1.SuspendLayout();
            barraDeHerramientas.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { iconMenuItem1, iconMenuItem3, iconMenuItem2 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(4, 1, 0, 1);
            menuStrip1.Size = new Size(670, 30);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // iconMenuItem1
            // 
            iconMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { SubMenuUsuariosApi, SubMenuEmpleadosApi, SubMenuVehiculosApi, SubMenuTramitesApi, SubMenuUsuariosTramitesApi, SubMenuTurnosApi, SubMenuPagosApi });
            iconMenuItem1.IconChar = FontAwesome.Sharp.IconChar.House;
            iconMenuItem1.IconColor = Color.Black;
            iconMenuItem1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem1.Name = "iconMenuItem1";
            iconMenuItem1.Size = new Size(89, 28);
            iconMenuItem1.Text = "Principal";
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
            SubMenuUsuariosTramitesApi.Text = "Usuarios por trámite";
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
            iconMenuItem3.DropDownItems.AddRange(new ToolStripItem[] { SubMenuListadoUsuarios, SubMenuListadoEmpleados, SubMenuVehiculosPorUsuario, SubMenuTurnosPorEmpleado, SubMenuListadoTramites, SubMenuUsuariosPorTramite, SubMenuListadoPagos });
            iconMenuItem3.IconChar = FontAwesome.Sharp.IconChar.Print;
            iconMenuItem3.IconColor = Color.Black;
            iconMenuItem3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem3.Name = "iconMenuItem3";
            iconMenuItem3.Size = new Size(89, 28);
            iconMenuItem3.Text = "Reportes";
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
            SubMenuUsuariosPorTramite.Text = "Usuarios agrupados por Trámite";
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
            barraDeHerramientas.Items.AddRange(new ToolStripItem[] { btnToolUsuarios, btnToolImprimir });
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
            btnToolUsuarios.Size = new Size(53, 44);
            btnToolUsuarios.Text = "Usuarios";
            btnToolUsuarios.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolUsuarios.Click += btnToolUsuarios_Click;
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
            Text = "Gestoría del Automotor";
            WindowState = FormWindowState.Maximized;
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
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoUsuarios;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoEmpleados;
        private FontAwesome.Sharp.IconMenuItem SubMenuVehiculosPorUsuario;
        private FontAwesome.Sharp.IconMenuItem SubMenuTurnosPorEmpleado;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoTramites;
        private FontAwesome.Sharp.IconMenuItem SubMenuUsuariosPorTramite;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoPagos;
        private ToolStrip barraDeHerramientas;
        private FontAwesome.Sharp.IconToolStripButton btnToolUsuarios;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimir;
    }
}