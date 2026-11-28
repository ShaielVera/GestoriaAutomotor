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
    public partial class UsuariosViewReport : Form
    {
        ReportViewer _report;
        UsuariosApiService _usuariosService = new UsuariosApiService();
        List<Usuario>? listadoUsuarios;

        public UsuariosViewReport() //Sin recepción de parámetros, para mostrar todos los registros
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public UsuariosViewReport(List<Usuario>? usuarios) //Con recepción de parámetros, para mostrar el listado filtrado de la grilla
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
            listadoUsuarios = usuarios;
        }

        private async void UsuariosViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.Usuarios.rdlc";

            var usuarios = listadoUsuarios ?? await _usuariosService.GetAllAsync();

            var listaUsuarios = usuarios?.OrderBy(u => u.Apellido)
                .ThenBy(u => u.Nombre)
                .Select(u => new
            {
                u.Id,
                u.Nombre,
                u.Apellido,
                u.Dni,
                u.Telefono
            }).ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSUsuarios", listaUsuarios));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
