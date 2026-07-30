using System;
using System.Windows.Forms;
using CityFleet.Controllers;
using CityFleet.Models;

namespace CityFleet.Views
{
    public partial class OrdersForm : Form
    {
        private readonly FleetController _controller;

        internal OrdersForm(FleetController controller)
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.Manual;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            _controller = controller;

            UzupelnijListePojazdow();
            OdswiezListe();
        }

        private void UzupelnijListePojazdow()
        {
            cmbPojazdy.Items.Clear();
            cmbPojazdy.Items.Add("Automatycznie (Najbliższy wolny)");

            
            var pojazdy = _controller.PobierzWszystkiePojazdy();
            foreach (var p in pojazdy)
            {
                cmbPojazdy.Items.Add($"{p.Nazwa} [ID: {p.Id}] ({p.Status})");
            }

            
            cmbPojazdy.SelectedIndex = 0;
        }

        private void OdswiezListe()
        {
            dgvZlecenia.DataSource = null;
            dgvZlecenia.DataSource = _controller.PobierzWszystkieZlecenia();
        }

        private void btnUtworzZlecenie_Click(object sender, EventArgs e)
        {
            var cel = new PunktMapy((float)numCelX.Value, (float)numCelY.Value);
            string opis = txtOpis.Text;

            if (string.IsNullOrWhiteSpace(opis))
            {
                if (chkNiestandardowyStart.Checked)
                    opis = $"Transport z X:{(int)numStartX.Value} Y:{(int)numStartY.Value} do X:{(int)cel.X} Y:{(int)cel.Y}";
                else
                    opis = $"Transport do X:{(int)cel.X} Y:{(int)cel.Y}";
            }

            Zlecenie noweZlecenie;
            if (chkNiestandardowyStart.Checked)
            {
                
                var start = new PunktMapy((float)numStartX.Value, (float)numStartY.Value);
                noweZlecenie = new Zlecenie(start, cel, opis);
            }
            else
            {
                
                noweZlecenie = new Zlecenie(cel, opis);
            }


            
            if (cmbPojazdy.SelectedIndex > 0)
            {
                
                var wybraneAuto = _controller.PobierzWszystkiePojazdy()[cmbPojazdy.SelectedIndex - 1];
                noweZlecenie.PojazdId = wybraneAuto.Id; 
            }
            else
            {
                noweZlecenie.PojazdId = "Brak"; 
            }

            
            _controller.DodajZlecenie(noweZlecenie);

            OdswiezListe();
            
            txtOpis.Clear();

            
            numCelX.Value = numCelX.Minimum;
            numCelY.Value = numCelY.Minimum;
            numStartX.Value = numStartX.Minimum;
            numStartY.Value = numStartY.Minimum;

            chkNiestandardowyStart.Checked = false;
            cmbPojazdy.SelectedIndex = 0;
        }
        private void chkNiestandardowyStart_CheckedChanged(object sender, EventArgs e)
        {
            
            numStartX.Enabled = chkNiestandardowyStart.Checked;
            numStartY.Enabled = chkNiestandardowyStart.Checked;
        }
        private void dgvZlecenia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
        }
    }
}
