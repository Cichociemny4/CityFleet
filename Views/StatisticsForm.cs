using System;
using System.Linq;
using System.Windows.Forms;
using CityFleet.Controllers;

namespace CityFleet.Views
{
    public partial class StatisticsForm : Form
    {
        internal StatisticsForm(FleetController controller)
        {
            InitializeComponent();

            var pojazdy = controller.PobierzWszystkiePojazdy();

            // Obliczanie statystyk przy użyciu LINQ
            int suma = pojazdy.Count;
            int wTrasie = pojazdy.Count(p => p.Status == Models.StatusPojazdu.WTrasie);
            int awarie = pojazdy.Count(p => p.Status == Models.StatusPojazdu.Awaria);

            // Wyświetlenie wyników w UI
            lblSumaPojazdow.Text = $"Wszystkie pojazdy w systemie: {suma}";
            lblWTrasie.Text = $"Pojazdy realizujące zlecenia: {wTrasie}";
            lblAwarie.Text = $"Pojazdy wyłączone (awaria): {awarie}";
        }
    }
}
