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
    public partial class EmpleadosViewReport : Form
    {
        ReportViewer _report;
        EmpleadosApiService _empleadosService = new EmpleadosApiService();
        List<Empleado>? listadoEmpleados;

        public EmpleadosViewReport() //Sin recepción de parámetros, para mostrar todos los registros
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public EmpleadosViewReport(List<Empleado>? empleados) //Con recepción de parámetros, para mostrar el listado filtrado de la grilla
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
            listadoEmpleados = empleados;
        }

        private async void EmpleadosViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.Empleados.rdlc";

            var empleados = listadoEmpleados ?? await _empleadosService.GetAllAsync();

            var listaEmpleados = empleados?.OrderBy(e => e.Apellido)
                .ThenBy(e => e.Nombre)
                .Select(e => new
            {
                e.Id,
                Empleado = e.Apellido + " " + e.Nombre,
                e.Cargo,
                e.Telefono
            }).ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSEmpleados", listaEmpleados));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
