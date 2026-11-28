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

        public VehiculosAgrupadoPorUsuarioViewReport() //Sin recepción de parámetros, para mostrar todos los registros
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public VehiculosAgrupadoPorUsuarioViewReport(List<Vehiculo>? vehiculos) //Con recepción de parámetros, para mostrar el listado filtrado de la grilla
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

            var listaVehiculos = vehiculos?.OrderBy(v => v.Usuario?.Apellido)
                .ThenBy(v => v.Usuario?.Nombre)
                .ThenBy(v => v.Patente)
                .Select(v => new
            {
                v.Id,
                Usuario = v.Usuario?.Apellido + " " + v.Usuario?.Nombre,
                v.Patente,
                v.Marca,
                v.Modelo,
                v.Tipo,
                Anio = v.Anio.ToString()
            }).ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSVehiculos", listaVehiculos));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
