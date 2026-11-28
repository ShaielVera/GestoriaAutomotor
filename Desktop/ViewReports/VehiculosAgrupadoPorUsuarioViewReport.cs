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
    public partial class VehiculosAgrupadoPorUsuarioViewReport : Form
    {
        ReportViewer _report;
        VehiculosApiService _vehiculosService = new VehiculosApiService();
        List<Vehiculo>? listadoVehiculos;

        public VehiculosAgrupadoPorUsuarioViewReport() //Sin recepción de parámetros, para mostrar todos los vehiculos
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public VehiculosAgrupadoPorUsuarioViewReport(List<Vehiculo>? vehiculos) //Con recepción de parámetros, para mostrar un listado filtrado de vehiculos
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
            listadoVehiculos = vehiculos;
        }

        private async void VehiculosAgrupadoPorUsuarioViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.VehiculosxUsuario.rdlc";

            var vehiculos = listadoVehiculos ?? await _vehiculosService.GetAllAsync();

            var listaVehiculos = vehiculos?.Select(v => new
            {
                v.Id,
                Usuario = v.Usuario?.Apellido + " " + v.Usuario?.Nombre,
                v.Patente,
                v.Marca,
                v.Modelo,
                Anio = v.Anio.ToString()
            }).OrderBy(v => v.Usuario)
              .ThenBy(v => v.Patente)
              .ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSVehiculos", listaVehiculos));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
