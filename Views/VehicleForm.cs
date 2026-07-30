using System;
using System.Windows.Forms;
using CityFleet.Controllers;
using CityFleet.Models;

namespace CityFleet.Views
{
    public partial class VehicleForm : Form
    {
        private readonly FleetController _controller;

        internal VehicleForm(FleetController controller)
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.Manual;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            _controller = controller;
            OdswiezListe();
        }

        private void OdswiezListe()
        {
            dgvPojazdy.DataSource = null;
            dgvPojazdy.DataSource = _controller.PobierzWszystkiePojazdy();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNazwa.Text))
            {
                MessageBox.Show("Nazwa pojazdu nie może być pusta!", "Błąd walidacji",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("ID pojazdu nie może być puste!", "Błąd walidacji",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var nowy = new Pojazd(
                txtId.Text,
                txtNazwa.Text,
                new PunktMapy((float)numX.Value, (float)numY.Value)
            );
            _controller.DodajPojazd(nowy);
            OdswiezListe();

            txtId.Clear();
            txtNazwa.Clear();
            numX.Value = numX.Minimum;
            numY.Value = numY.Minimum;
        }

        private void btnUsun_Click(object sender, EventArgs e)
        {
            if (dgvPojazdy.CurrentRow?.DataBoundItem is Pojazd wybranyPojazd)
            {
                _controller.UsunPojazd(wybranyPojazd.Id);
                OdswiezListe();
            }
        }

        private void dgvPojazdyGlowne_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
        }
    }
}
