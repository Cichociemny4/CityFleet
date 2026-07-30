using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CityFleet.Models;

namespace CityFleet.Controllers
{
    internal class FleetController
    {
        private readonly List<Pojazd> _pojazdy = new List<Pojazd>();
        private readonly List<Zlecenie> _zlecenia = new List<Zlecenie>();
        private const string PlikZapisu = "dane_floty.json";

        public List<Pojazd> PobierzWszystkiePojazdy() => _pojazdy;
        public List<Zlecenie> PobierzWszystkieZlecenia() => _zlecenia;

        public event Action<string> ZmianaStatusuAplikacji;
        public event Action FlotaZmieniona;

        public FleetController()
        {
            WczytajZPliku();
        }

        public void DodajPojazd(Pojazd nowyPojazd)
        {
            _pojazdy.Add(nowyPojazd);
            ZmianaStatusuAplikacji?.Invoke($"Dodano pojazd: {nowyPojazd.Nazwa} [ID: {nowyPojazd.Id}]");

            ZapiszDoPliku();

            FlotaZmieniona?.Invoke();
        }

        public void DodajZlecenie(Zlecenie noweZlecenie)
        {
            _zlecenia.Add(noweZlecenie);
            ZmianaStatusuAplikacji?.Invoke($"Dodano nowe zlecenie do kolejki (ID: {noweZlecenie.Id})");

            ZapiszDoPliku();

            PrzetwarzajKolejkeZlecen();
        }

        public bool UsunPojazd(string idPojazdu)
        {
            var pojazd = _pojazdy.FirstOrDefault(p => p.Id == idPojazdu);
            if (pojazd != null)
            {
                bool usunieto = _pojazdy.Remove(pojazd);
                if (usunieto) ZapiszDoPliku();
                return usunieto;
            }
            return false;
        }

        public void AktualizujStanSymulacji()
        {
            bool czyStanSieZmienil = false;

            foreach (var pojazd in _pojazdy)
            {
                StatusPojazdu poprzedniStatus = pojazd.Status;

                pojazd.RuchKrok();

                if (poprzedniStatus == StatusPojazdu.WTrasie && pojazd.Status == StatusPojazdu.Dostepny)
                {
                    var zrealizowane = _zlecenia.FirstOrDefault(z => z.PojazdId == pojazd.Id && z.Status == StatusZlecenia.WRealizacji);
                    if (zrealizowane != null)
                    {
                        zrealizowane.Status = StatusZlecenia.Zakonczone;
                        czyStanSieZmienil = true;
                    }
                }
            }

            PrzetwarzajKolejkeZlecen();

            if (czyStanSieZmienil)
            {
                ZapiszDoPliku();
            }
        }

        private void PrzetwarzajKolejkeZlecen()
        {
            var oczekujace = _zlecenia.Where(z => z.Status == StatusZlecenia.Oczekujace).ToList();
            bool czyPrzypisanoZlecenie = false;

            foreach (var zlecenie in oczekujace)
            {
                Pojazd najlepszeAuto = null;

                if (!string.IsNullOrEmpty(zlecenie.PojazdId) && zlecenie.PojazdId != "Brak")
                {
                    var auto = _pojazdy.FirstOrDefault(p => p.Id == zlecenie.PojazdId);
                    if (auto != null && auto.Status == StatusPojazdu.Dostepny)
                    {
                        najlepszeAuto = auto;
                    }
                }
                else
                {
                    var wolneAuta = _pojazdy.Where(p => p.Status == StatusPojazdu.Dostepny).ToList();

                    PunktMapy punktOdniesienia = zlecenie.PunktStartowy ?? zlecenie.PunktDocelowy;

                    najlepszeAuto = wolneAuta
                        .OrderBy(p => Math.Sqrt(Math.Pow(punktOdniesienia.X - p.AktualnaPozycja.X, 2) +
                                               Math.Pow(punktOdniesienia.Y - p.AktualnaPozycja.Y, 2)))
                        .FirstOrDefault();
                }

                if (najlepszeAuto != null)
                {
                    zlecenie.Status = StatusZlecenia.WRealizacji;
                    zlecenie.PojazdId = najlepszeAuto.Id;

                    PunktMapy bezpiecznyStart = zlecenie.PunktStartowy ?? najlepszeAuto.AktualnaPozycja;

                    najlepszeAuto.UstawNowaTrase(bezpiecznyStart, zlecenie.PunktDocelowy);
                    
                    czyPrzypisanoZlecenie = true;
                }
            }

            if (czyPrzypisanoZlecenie)
            {
                ZapiszDoPliku();
            }
        }

        #region Zapis i Odczyt stanu (JSON Persistence)
        public void ZapiszDoPliku()
        {
            try
            {
                var stan = new StanAplikacjiDto { Pojazdy = _pojazdy, Zlecenia = _zlecenia };
                string json = JsonSerializer.Serialize(stan, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(PlikZapisu, json);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Błąd zapisu JSON: " + ex.Message); }
        }

        public void WczytajZPliku()
        {
            if (!File.Exists(PlikZapisu)) return;
            try
            {
                string json = File.ReadAllText(PlikZapisu);
                var stan = JsonSerializer.Deserialize<StanAplikacjiDto>(json);
                if (stan != null)
                {
                    _pojazdy.Clear(); _pojazdy.AddRange(stan.Pojazdy ?? new List<Pojazd>());
                    _zlecenia.Clear(); _zlecenia.AddRange(stan.Zlecenia ?? new List<Zlecenie>());
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Błąd odczytu JSON: " + ex.Message); }
        }

        private class StanAplikacjiDto
        {
            public List<Pojazd> Pojazdy { get; set; } = new List<Pojazd>();
            public List<Zlecenie> Zlecenia { get; set; } = new List<Zlecenie>();
        }

        public Pojazd? ZnajdzNajblizszyWolnyPojazd(PunktMapy celZlecenia)
        {
            Pojazd? najblizszy = null;
            double najmniejszyDystans = double.MaxValue;

            foreach (var pojazd in _pojazdy)
            {
                if (pojazd.Status == StatusPojazdu.Dostepny)
                {
                    double dystans = Math.Sqrt(Math.Pow(celZlecenia.X - pojazd.AktualnaPozycja.X, 2) +
                                               Math.Pow(celZlecenia.Y - pojazd.AktualnaPozycja.Y, 2));

                    if (dystans < najmniejszyDystans)
                    {
                        najmniejszyDystans = dystans;
                        najblizszy = pojazd;
                    }
                }
            }
            return najblizszy;
        }
        #endregion
    }
}