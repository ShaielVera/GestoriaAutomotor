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
    public partial class FichaTramiteViewReport : Form
    {
        ReportViewer _report;
        TramitesApiService _tramitesService = new TramitesApiService();
        UsuariosTramitesApiService _participantesService = new UsuariosTramitesApiService();
        TurnosApiService _turnosService = new TurnosApiService();
        PagosApiService _pagosService = new PagosApiService();
        List<Tramite>? listadoTramites;

        public FichaTramiteViewReport() //Sin recepción de parámetros, para mostrar la ficha de todos los trámites
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
        }

        public FichaTramiteViewReport(List<Tramite>? tramites) //Con recepción de parámetros, para mostrar la ficha de los trámites recibidos
        {
            InitializeComponent();
            _report = new ReportViewer();
            _report.Dock = DockStyle.Fill;
            this.Controls.Add(_report);
            listadoTramites = tramites;
        }

        private async void FichaTramiteViewReport_Load(object sender, EventArgs e)
        {
            _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.FichaTramite.rdlc";

            var tramites = listadoTramites ?? await _tramitesService.GetAllAsync() ?? new List<Tramite>();
            var participantes = await _participantesService.GetAllAsync() ?? new List<UsuarioTramite>();
            var turnos = await _turnosService.GetAllAsync() ?? new List<Turno>();
            var pagos = await _pagosService.GetAllAsync() ?? new List<Pago>();

            //cada fila del reporte es un renglon de la ficha: un participante, un turno o un pago
            var filas = new List<FilaFicha>();
            foreach (var tramite in tramites.OrderBy(t => t.FechaInicio).ThenBy(t => t.Id))
            {
                string titulo = tramite.ToString();
                string info1 = $"Estado: {tramite.Estado}          Inicio: {tramite.FechaInicio:dd/MM/yyyy}";
                string info2 = $"Vehículo: {tramite.Vehiculo?.Marca} {tramite.Vehiculo?.Modelo} ({tramite.Vehiculo?.Patente})          Titular: {tramite.Vehiculo?.Usuario}";

                //participantes del tramite
                var participantesDelTramite = participantes.Where(p => p.TramiteId == tramite.Id).ToList();
                foreach (var p in participantesDelTramite)
                    filas.Add(new FilaFicha(tramite.Id, 1, titulo, info1, info2, "Participantes", p.Usuario?.ToString(), p.RolUsuario));
                if (participantesDelTramite.Count == 0)
                    filas.Add(new FilaFicha(tramite.Id, 1, titulo, info1, info2, "Participantes", "Sin participantes cargados", ""));

                //turnos: los activos y los que ya se cerraron con un pago (estan eliminados)
                var turnosDelTramite = turnos.Where(t => t.TramiteId == tramite.Id)
                    .Concat(pagos.Where(p => p.Turno != null && p.Turno.TramiteId == tramite.Id).Select(p => p.Turno!))
                    .GroupBy(t => t.Id).Select(grupo => grupo.First())
                    .OrderBy(t => t.Fecha).ThenBy(t => t.Hora).ToList();
                foreach (var t in turnosDelTramite)
                    filas.Add(new FilaFicha(tramite.Id, 2, titulo, info1, info2, "Turnos", $"{t.Fecha:dd/MM/yyyy} {t.Hora:HH:mm}",
                        t.IsDeleted ? "Cerrado (pagado)" : $"Empleado: {t.Empleado}"));
                if (turnosDelTramite.Count == 0)
                    filas.Add(new FilaFicha(tramite.Id, 2, titulo, info1, info2, "Turnos", "Sin turnos", ""));

                //pagos
                var pagosDelTramite = pagos.Where(p => p.Turno != null && p.Turno.TramiteId == tramite.Id).OrderBy(p => p.FechaPago).ToList();
                foreach (var p in pagosDelTramite)
                    filas.Add(new FilaFicha(tramite.Id, 3, titulo, info1, info2, "Pagos", $"{p.FechaPago:dd/MM/yyyy} - {p.MetodoPago}",
                        $"{p.Monto:C2} - {p.EstadoPago}"));
                if (pagosDelTramite.Count == 0)
                    filas.Add(new FilaFicha(tramite.Id, 3, titulo, info1, info2, "Pagos", "Sin pagos", ""));
            }

            _report.LocalReport.DataSources.Add(new ReportDataSource("DSFicha", filas));
            _report.SetDisplayMode(DisplayMode.PrintLayout);
            _report.ZoomMode = ZoomMode.Percent;
            _report.ZoomPercent = 100;

            _report.RefreshReport();
        }

        //un renglon de la ficha (el reporte lee estas propiedades)
        public class FilaFicha
        {
            public int Id { get; set; }
            public int Orden { get; set; }
            public string Tramite { get; set; }
            public string Info1 { get; set; }
            public string Info2 { get; set; }
            public string Seccion { get; set; }
            public string Detalle { get; set; }
            public string Extra { get; set; }

            public FilaFicha(int id, int orden, string tramite, string info1, string info2, string seccion, string? detalle, string? extra)
            {
                Id = id;
                Orden = orden;
                Tramite = tramite;
                Info1 = info1;
                Info2 = info2;
                Seccion = seccion;
                Detalle = detalle ?? "";
                Extra = extra ?? "";
            }
        }
    }
}
