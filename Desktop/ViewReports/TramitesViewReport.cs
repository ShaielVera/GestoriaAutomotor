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
    public partial class TramitesViewReport : Form
    {
        ReportViewer _report;
        TramitesApiService _tramitesService = new TramitesApiService();
        List<Tramite>? listadoTramites;

        public TramitesViewReport() //Sin recepción de parámetros, para mostrar todos los registros
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public TramitesViewReport(List<Tramite>? tramites) //Con recepción de parámetros, para mostrar el listado filtrado de la grilla
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
            listadoTramites = tramites;
        }

        private async void TramitesViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.Tramites.rdlc";

            var tramites = listadoTramites ?? await _tramitesService.GetAllAsync();

            var listaTramites = tramites?.OrderBy(t => t.FechaInicio)
                .ThenBy(t => t.TipoTramite)
                .Select(t => new
            {
                t.Id,
                Fecha = t.FechaInicio.ToString("dd/MM/yyyy"),
                Tramite = t.TipoTramite,
                t.Estado,
                Patente = t.Vehiculo?.Patente,
                Vehiculo = t.Vehiculo?.Marca + " " + t.Vehiculo?.Modelo
            }).ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSTramites", listaTramites));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
