using System;
using System.Drawing;
using System.Windows.Forms;
using CityFleet.Controllers;
using CityFleet.Models;

namespace CityFleet.Views
{
    public partial class MainForm : Form
    {
        private readonly FleetController _fleetController;
        private readonly RouteController _routeController;
        private readonly SaveController _saveController;

        
        private Image _obrazMapy;
        private Image _ikonkaAuta;

        private readonly System.Windows.Forms.Timer _timerStatusu;

        public MainForm()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblStatus.Text = "";

            
            _fleetController = new FleetController();
            _routeController = new RouteController(_fleetController);
            _saveController = new SaveController();

            _fleetController.ZmianaStatusuAplikacji += PokazKomunikatStatusu;

            
            try
            {
                _obrazMapy = Image.FromFile(@"Assets\mapa.png");
                _ikonkaAuta = Image.FromFile(@"Assets\auto.png");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd ładowania grafik: " + ex.Message);
            }

            
            _routeController.WymaganeOdswiezenieMapy += () => {
                panelMapa.Invalidate();     
                dgvPojazdyGlowne.Refresh(); 
            };

            _fleetController.FlotaZmieniona += () => {
                panelMapa.Invalidate();
                OdswiezListeNaGłównym();
            };

            _timerStatusu = new System.Windows.Forms.Timer();
            _timerStatusu.Interval = 3000; 
            _timerStatusu.Tick += TimerStatusu_Tick;

            
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panelMapa, new object[] { true });

            
            OdswiezListeNaGłównym();
        }

        private void PokazKomunikatStatusu(string tekst)
        {
            lblStatus.Text = tekst;

            _timerStatusu.Stop();  
            _timerStatusu.Start(); 
        }

        
        private void TimerStatusu_Tick(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            _timerStatusu.Stop();
        }

        
        private void OdswiezListeNaGłównym()
        {
            dgvPojazdyGlowne.DataSource = null;
            dgvPojazdyGlowne.DataSource = _fleetController.PobierzWszystkiePojazdy();
            dgvPojazdyGlowne.Refresh();
        }

        
        private void panelMapa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            
            if (_obrazMapy != null)
            {
                g.DrawImage(_obrazMapy, 0, 0, panelMapa.Width, panelMapa.Height);
            }
            else
            {
                g.Clear(Color.LightGray); 
            }

            
            foreach (var pojazd in _fleetController.PobierzWszystkiePojazdy())
            {
                
                if (pojazd.Status == StatusPojazdu.WTrasie)
                {
                    PunktMapy nastepnyCel = pojazd.ZaplanowanaTrasa.PobierzNastepnyPunkt();
                    if (nastepnyCel != null)
                    {
                        
                        using (Pen penTrasy = new Pen(Color.Red, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                        {
                            g.DrawLine(penTrasy, pojazd.AktualnaPozycja.X, pojazd.AktualnaPozycja.Y, nastepnyCel.X, nastepnyCel.Y);
                        }
                    }
                }

                
                if (_ikonkaAuta != null)
                {
                    g.DrawImage(_ikonkaAuta, pojazd.AktualnaPozycja.X - 16, pojazd.AktualnaPozycja.Y - 16, 32, 32);
                }

                
                string tekstStatusu = $"{pojazd.Nazwa} ({pojazd.Status})";
                if (pojazd.Status == StatusPojazdu.WTrasie)
                {
                    tekstStatusu += $" | ETA: {pojazd.CzasDojazduSekundy}s";
                }

                g.DrawString(tekstStatusu, this.Font, Brushes.Black, pojazd.AktualnaPozycja.X - 20, pojazd.AktualnaPozycja.Y + 18);
            }
        }

        

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_routeController.CzyUruchomiona)
            {
                _routeController.Stop();
                btnStart.Text = "Start Symulacji";
                PokazKomunikatStatusu("Zatrzymano symulację floty.");
            }
            else
            {
                _routeController.Start();
                btnStart.Text = "Stop Symulacji";
                PokazKomunikatStatusu("Wystartowano symulację floty!");
            }
        }

        private void btnDodajPojazd_Click(object sender, EventArgs e)
        {
            VehicleForm otwarteOkno = (VehicleForm)Application.OpenForms["VehicleForm"];

            if (otwarteOkno != null)
            {
                
                otwarteOkno.WindowState = FormWindowState.Normal;
                otwarteOkno.BringToFront();
                otwarteOkno.Activate();
            }
            else
            {
                
                var form = new VehicleForm(_fleetController);

                
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(this.Location.X + 50, this.Location.Y + 50);

                form.Show();
            }

            OdswiezListeNaGłównym();
            panelMapa.Invalidate();
        }

        private void btnDodajZlecenie_Click(object sender, EventArgs e)
        {
            OrdersForm otwarteOkno = (OrdersForm)Application.OpenForms["OrdersForm"];

            if (otwarteOkno != null)
            {
                
                otwarteOkno.WindowState = FormWindowState.Normal;
                otwarteOkno.BringToFront();
                otwarteOkno.Activate();
            }
            else
            {
                
                var form = new OrdersForm(_fleetController);

                
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(this.Location.X + 120, this.Location.Y + 80);

                form.Show();
            }

            OdswiezListeNaGłównym(); 
            panelMapa.Invalidate();
        }

        private void btnStatystyki_Click(object sender, EventArgs e)
        {
            
            StatisticsForm otwarteOkno = (StatisticsForm)Application.OpenForms["StatisticsForm"];

            if (otwarteOkno != null)
            {
                
                otwarteOkno.WindowState = FormWindowState.Normal;
                otwarteOkno.BringToFront();
                otwarteOkno.Activate();
            }
            else
            {
                
                var form = new StatisticsForm(_fleetController);
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(this.Location.X + 80, this.Location.Y + 120);
                form.Show();
            }
        }

        private void dgvPojazdyGlowne_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
        }
    }
}