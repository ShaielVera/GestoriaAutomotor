using Desktop.Services;
using Microsoft.Reporting.WinForms;
using Services.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desktop.ViewReports
{
    public partial class UsuariosTramitesViewReport : Form
    {
        ReportViewer _report;
        UsuariosTramitesApiService _usuariosTramitesService = new UsuariosTramitesApiService();
        List<UsuarioTramite>? listadoUsuariosTramites;

        public UsuariosTramitesViewReport() //Sin recepción de parámetros, para mostrar todos los registros
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public UsuariosTramitesViewReport(List<UsuarioTramite>? usuariosTramites) //Con recepción de parámetros, para mostrar el listado filtrado de la grilla
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
            listadoUsuariosTramites = usuariosTramites;
        }

        private async void UsuariosTramitesViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.UsuariosxTramite.rdlc";

            var usuariosTramites = listadoUsuariosTramites ?? await _usuariosTramitesService.GetAllAsync();

            var listaUsuariosTramites = usuariosTramites?.OrderBy(ut => ut.Tramite?.TipoTramite)
                .ThenBy(ut => ut.Usuario?.Apellido)
                .Select(ut => new
            {
                ut.Id,
                Tramite = ut.Tramite?.ToString(),
                Usuario = ut.Usuario?.Apellido + " " + ut.Usuario?.Nombre,
                Rol = ut.RolUsuario
            }).ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSUsuariosTramites", listaUsuariosTramites));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
