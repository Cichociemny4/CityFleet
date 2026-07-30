using System;
using System.ComponentModel;

namespace CityFleet.Models
{
    public enum StatusZlecenia { Oczekujace, WRealizacji, Zakonczone }

    public class Zlecenie
    {
        public string Id { get; set; }
        public string Opis { get; set; }
        public StatusZlecenia Status { get; set; }
        public string PojazdId { get; set; }

        [Browsable(false)]
        public PunktMapy PunktDocelowy { get; set; }

        [Browsable(false)]
        public PunktMapy PunktStartowy { get; set; }

        public string Cel => PunktDocelowy != null ? $"X: {(int)PunktDocelowy.X}, Y: {(int)PunktDocelowy.Y}" : "-";

        public Zlecenie(string id, string opis, PunktMapy punktDocelowy)
        {
            Id = id;
            Opis = opis;
            PunktDocelowy = punktDocelowy;
            Status = StatusZlecenia.Oczekujace;
            PojazdId = "Brak";
        }

        public Zlecenie(PunktMapy punktDocelowy, string opis = "")
        {
            Id = Guid.NewGuid().ToString().Substring(0, 5);
            Opis = opis;
            PunktDocelowy = punktDocelowy;
            Status = StatusZlecenia.Oczekujace;
            PojazdId = "Brak";
        }

        public Zlecenie()
        {
            PojazdId = "Brak";
            Status = StatusZlecenia.Oczekujace;
        }

        public Zlecenie(PunktMapy punktStartowy, PunktMapy punktDocelowy, string opis = "")
        {
            Id = Guid.NewGuid().ToString().Substring(0, 5);
            Opis = opis;
            PunktStartowy = punktStartowy;
            PunktDocelowy = punktDocelowy;
            Status = StatusZlecenia.Oczekujace;
            PojazdId = "Brak";
        }
    }
}