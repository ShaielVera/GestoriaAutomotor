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
    public partial class TurnosAgrupadoPorEmpleadoViewReport : Form
    {
        ReportViewer _report;
        TurnosApiService _turnosService = new TurnosApiService();
        List<Turno>? listadoTurnos;

        public TurnosAgrupadoPorEmpleadoViewReport() //Sin recepción de parámetros, para mostrar todos los registros
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public TurnosAgrupadoPorEmpleadoViewReport(List<Turno>? turnos) //Con recepción de parámetros, para mostrar el listado filtrado de la grilla
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
            listadoTurnos = turnos;
        }

        private async void TurnosAgrupadoPorEmpleadoViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.TurnosxEmpleado.rdlc";

            var turnos = listadoTurnos ?? await _turnosService.GetAllAsync();

            var listaTurnos = turnos?.OrderBy(t => t.Empleado?.Apellido)
                .ThenBy(t => t.Fecha)
                .ThenBy(t => t.Hora)
                .Select(t => new
            {
                t.Id,
                Empleado = t.Empleado?.Apellido + " " + t.Empleado?.Nombre,
                Fecha = t.Fecha.ToString("dd/MM/yyyy"),
                Hora = t.Hora.ToString("HH:mm"),
                Tramite = t.Tramite?.ToString()
            }).ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSTurnos", listaTurnos));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
