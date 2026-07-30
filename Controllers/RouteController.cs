using System;
using System.Windows.Forms;
using CityFleet.Models;

namespace CityFleet.Controllers
{
    internal class RouteController
    {
        private readonly System.Windows.Forms.Timer _timerSymulacji;
        private readonly FleetController _fleetController;

        
        public event Action WymaganeOdswiezenieMapy;

        public RouteController(FleetController fleetController)
        {
            _fleetController = fleetController;

            _timerSymulacji = new System.Windows.Forms.Timer();
            _timerSymulacji.Interval = 50; 
            _timerSymulacji.Tick += TimerSymulacji_Tick;
        }

        public void Start() => _timerSymulacji.Start();
        public void Stop() => _timerSymulacji.Stop();
        public bool CzyUruchomiona => _timerSymulacji.Enabled;

        private void TimerSymulacji_Tick(object sender, EventArgs e)
        {
            
            _fleetController.AktualizujStanSymulacji();

            WymaganeOdswiezenieMapy?.Invoke();
        }
    }
}
