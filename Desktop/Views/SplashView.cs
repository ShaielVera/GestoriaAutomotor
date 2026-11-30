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

namespace Desktop.Views
{
    public partial class SplashView : Form
    {
        bool dataReady = false;
        bool printReady = false;

        public SplashView()
        {
            InitializeComponent();
        }

        private void SplashView_Load(object sender, EventArgs e)
        {

        }

        private void timer_Tick(object sender, EventArgs e)
        {
            progressBar.Increment(5);
            if (dataReady && printReady && progressBar.Value >= 100)
            {
                timer.Stop();
                this.Hide();
                IniciarSesionView iniciarSesionView = new IniciarSesionView();
                iniciarSesionView.ShowDialog();
                this.Close();
            }
        }

        private async Task GetData()
        {
            await Task.Run(() =>
            {
                UsuariosApiService _usuariosService = new UsuariosApiService();
                // Simulate data loading
                var usuarios = _usuariosService.GetAllAsync().Result;
                dataReady = true;
            });
        }

        private async Task PrintReport()
        {
            await Task.Run(() =>
            {
                ReportViewer _report = new ReportViewer();
                _report.LocalReport.ReportEmbeddedResource = "Desktop.Reports.Usuarios.rdlc";

                var usuarios = new List<Usuario>
                {
                    new Usuario { Id = 1, Nombre = "Shaiel", Apellido = "Vera", Dni = "44496912", Telefono = "3498525137" },

                };

                _report.LocalReport.DataSources.Add(new ReportDataSource("DSUsuarios", usuarios));
                _report.SetDisplayMode(DisplayMode.PrintLayout);
                _report.ZoomMode = ZoomMode.Percent;
                _report.ZoomPercent = 100;

                _report.RefreshReport();
                printReady = true;
            });
        }

        private async void SplashView_Activated(object sender, EventArgs e)
        {
            var dataTask = GetData();
            var printTask = PrintReport();
            await Task.WhenAll(dataTask, printTask);
        }
    }
}
