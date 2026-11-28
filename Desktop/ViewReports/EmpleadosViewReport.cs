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

        public EmpleadosViewReport() //Sin recepción de parámetros, para mostrar todos los empleados
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        private async void EmpleadosViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.Empleados.rdlc";

            var empleados = await _empleadosService.GetAllAsync();

            var listaEmpleados = empleados?.Select(e => new
            {
                e.Id,
                Empleado = e.Apellido + " " + e.Nombre,
                e.Cargo
            }).ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSEmpleados", listaEmpleados));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
