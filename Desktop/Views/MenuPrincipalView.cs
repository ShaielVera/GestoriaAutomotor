using Desktop.ViewReports;
using Desktop.Views;

namespace Desktop
{
    public partial class MenuPrincipalView : Form
    {
        public MenuPrincipalView()
        {
            InitializeComponent();
            //logo de la gestoria en el fondo de la pantalla principal y el icono de la ventana
            this.BackgroundImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Imagenes", "logo.png"));
            this.BackgroundImageLayout = ImageLayout.Center;
            this.Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "Imagenes", "icono.ico"));
        }

        //Principal: vuelve al inicio, cerrando todas las pantallas abiertas dentro del menu
        private void iconMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (Form pantalla in this.MdiChildren)
            {
                pantalla.Close();
            }
        }

        private void SubMenuSalirDelSistema_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //antes de cerrar la aplicacion (con Salir o con la X) pedimos confirmacion
        private void MenuPrincipalView_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("¿Está seguro de salir del sistema?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void SubMenuUsuariosApi_Click(object sender, EventArgs e)
        {
            UsuariosApiView usuariosApiView = new();
            usuariosApiView.MdiParent = this;
            usuariosApiView.WindowState = FormWindowState.Maximized;
            usuariosApiView.Show();
        }

        private void SubMenuEmpleadosApi_Click(object sender, EventArgs e)
        {
            EmpleadosApiView empleadosApiView = new();
            empleadosApiView.MdiParent = this;
            empleadosApiView.WindowState = FormWindowState.Maximized;
            empleadosApiView.Show();
        }

        private void SubMenuVehiculosApi_Click(object sender, EventArgs e)
        {
            VehiculosApiView vehiculosApiView = new();
            vehiculosApiView.MdiParent = this;
            vehiculosApiView.WindowState = FormWindowState.Maximized;
            vehiculosApiView.Show();
        }

        private void SubMenuTramitesApi_Click(object sender, EventArgs e)
        {
            TramitesApiView tramitesApiView = new();
            tramitesApiView.MdiParent = this;
            tramitesApiView.WindowState = FormWindowState.Maximized;
            tramitesApiView.Show();
        }

        private void SubMenuUsuariosTramitesApi_Click(object sender, EventArgs e)
        {
            UsuariosTramitesApiView usuariosTramitesApiView = new();
            usuariosTramitesApiView.MdiParent = this;
            usuariosTramitesApiView.WindowState = FormWindowState.Maximized;
            usuariosTramitesApiView.Show();
        }

        private void SubMenuTurnosApi_Click(object sender, EventArgs e)
        {
            TurnosApiView turnosApiView = new();
            turnosApiView.MdiParent = this;
            turnosApiView.WindowState = FormWindowState.Maximized;
            turnosApiView.Show();
        }

        private void SubMenuPagosApi_Click(object sender, EventArgs e)
        {
            PagosApiView pagosApiView = new();
            pagosApiView.MdiParent = this;
            pagosApiView.WindowState = FormWindowState.Maximized;
            pagosApiView.Show();
        }

        private void SubMenuListadoUsuarios_Click(object sender, EventArgs e)
        {
            UsuariosViewReport usuariosViewReport = new();
            usuariosViewReport.MdiParent = this;
            usuariosViewReport.WindowState = FormWindowState.Maximized;
            usuariosViewReport.Show();
        }

        private void SubMenuListadoEmpleados_Click(object sender, EventArgs e)
        {
            EmpleadosViewReport empleadosViewReport = new();
            empleadosViewReport.MdiParent = this;
            empleadosViewReport.WindowState = FormWindowState.Maximized;
            empleadosViewReport.Show();
        }

        private void SubMenuVehiculosPorUsuario_Click(object sender, EventArgs e)
        {
            VehiculosAgrupadoPorUsuarioViewReport vehiculosAgrupadoPorUsuarioViewReport = new();
            vehiculosAgrupadoPorUsuarioViewReport.MdiParent = this;
            vehiculosAgrupadoPorUsuarioViewReport.WindowState = FormWindowState.Maximized;
            vehiculosAgrupadoPorUsuarioViewReport.Show();
        }

        private void SubMenuTurnosPorEmpleado_Click(object sender, EventArgs e)
        {
            TurnosAgrupadoPorEmpleadoViewReport turnosAgrupadoPorEmpleadoViewReport = new();
            turnosAgrupadoPorEmpleadoViewReport.MdiParent = this;
            turnosAgrupadoPorEmpleadoViewReport.WindowState = FormWindowState.Maximized;
            turnosAgrupadoPorEmpleadoViewReport.Show();
        }

        private void SubMenuListadoTramites_Click(object sender, EventArgs e)
        {
            TramitesViewReport tramitesViewReport = new();
            tramitesViewReport.MdiParent = this;
            tramitesViewReport.WindowState = FormWindowState.Maximized;
            tramitesViewReport.Show();
        }

        private void SubMenuUsuariosPorTramite_Click(object sender, EventArgs e)
        {
            UsuariosTramitesViewReport usuariosTramitesViewReport = new();
            usuariosTramitesViewReport.MdiParent = this;
            usuariosTramitesViewReport.WindowState = FormWindowState.Maximized;
            usuariosTramitesViewReport.Show();
        }

        private void SubMenuListadoPagos_Click(object sender, EventArgs e)
        {
            PagosViewReport pagosViewReport = new();
            pagosViewReport.MdiParent = this;
            pagosViewReport.WindowState = FormWindowState.Maximized;
            pagosViewReport.Show();
        }

        private void SubMenuFichasTramites_Click(object sender, EventArgs e)
        {
            FichaTramiteViewReport fichaTramiteViewReport = new();
            fichaTramiteViewReport.MdiParent = this;
            fichaTramiteViewReport.WindowState = FormWindowState.Maximized;
            fichaTramiteViewReport.Show();
        }

        private void btnToolUsuarios_Click(object sender, EventArgs e)
        {
            SubMenuUsuariosApi_Click(sender, e);
        }

        private void btnToolEmpleados_Click(object sender, EventArgs e)
        {
            SubMenuEmpleadosApi_Click(sender, e);
        }

        private void btnToolVehiculos_Click(object sender, EventArgs e)
        {
            SubMenuVehiculosApi_Click(sender, e);
        }

        private void btnToolTramites_Click(object sender, EventArgs e)
        {
            SubMenuTramitesApi_Click(sender, e);
        }

        private void btnToolUsuariosTramites_Click(object sender, EventArgs e)
        {
            SubMenuUsuariosTramitesApi_Click(sender, e);
        }

        private void btnToolTurnos_Click(object sender, EventArgs e)
        {
            SubMenuTurnosApi_Click(sender, e);
        }

        private void btnToolPagos_Click(object sender, EventArgs e)
        {
            SubMenuPagosApi_Click(sender, e);
        }

        private void btnToolImprimir_Click(object sender, EventArgs e)
        {
            SubMenuListadoUsuarios_Click(sender, e);
        }

        private void btnToolImprimirEmpleados_Click(object sender, EventArgs e)
        {
            SubMenuListadoEmpleados_Click(sender, e);
        }

        private void btnToolImprimirVehiculos_Click(object sender, EventArgs e)
        {
            SubMenuVehiculosPorUsuario_Click(sender, e);
        }

        private void btnToolImprimirTramites_Click(object sender, EventArgs e)
        {
            SubMenuListadoTramites_Click(sender, e);
        }

        private void btnToolImprimirUsuariosTramites_Click(object sender, EventArgs e)
        {
            SubMenuUsuariosPorTramite_Click(sender, e);
        }

        private void btnToolImprimirTurnos_Click(object sender, EventArgs e)
        {
            SubMenuTurnosPorEmpleado_Click(sender, e);
        }

        private void btnToolImprimirPagos_Click(object sender, EventArgs e)
        {
            SubMenuListadoPagos_Click(sender, e);
        }

        private void btnToolImprimirFichas_Click(object sender, EventArgs e)
        {
            SubMenuFichasTramites_Click(sender, e);
        }
    }
}
