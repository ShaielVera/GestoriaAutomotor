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
    public partial class PagosViewReport : Form
    {
        ReportViewer _report;
        PagosApiService _pagosService = new PagosApiService();
        List<Pago>? listadoPagos;

        public PagosViewReport() //Sin recepción de parámetros, para mostrar todos los registros
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public PagosViewReport(List<Pago>? pagos) //Con recepción de parámetros, para mostrar el listado filtrado de la grilla
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
            listadoPagos = pagos;
        }

        private async void PagosViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.Pagos.rdlc";

            var pagos = listadoPagos ?? await _pagosService.GetAllAsync();

            var listaPagos = pagos?.OrderBy(p => p.FechaPago)
                .Select(p => new
            {
                p.Id,
                Fecha = p.FechaPago.ToString("dd/MM/yyyy"),
                Tramite = p.Turno?.Tramite?.ToString(),
                Metodo = p.MetodoPago,
                Estado = p.EstadoPago,
                p.Monto
            }).ToList();

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSPagos", listaPagos));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }
    }
}
