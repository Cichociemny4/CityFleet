using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace CityFleet.Models
{
    public class Pojazd
    {
        [JsonInclude]
        public string Id { get; private set; }
        public string Nazwa { get; set; }
        [System.ComponentModel.Browsable(false)]
        public StatusPojazdu Status { get; set; }

        [System.ComponentModel.DisplayName("Status")]
        public string StatusWyswietlany
        {
            get
            {
                if (Status == StatusPojazdu.WTrasie) return "W trasie";
                if (Status == StatusPojazdu.Dostepny) return "Dostępny";
                return Status.ToString();
            }
        }

        [Browsable(false)]
        public PunktMapy AktualnaPozycja { get; set; }

        [Browsable(false)]
        public Trasa ZaplanowanaTrasa { get; private set; }

        [JsonIgnore]
        public string Pozycja => $"X: {(int)AktualnaPozycja.X}, Y: {(int)AktualnaPozycja.Y}";

        [JsonIgnore]
        public string ETA => Status == StatusPojazdu.WTrasie ? $"{CzasDojazduSekundy}s" : "-";

        [Browsable(false)]
        [JsonIgnore]
        public int CzasDojazduSekundy
        {
            get
            {
                if (Status != StatusPojazdu.WTrasie) return 0;
                PunktMapy nastepnyCel = ZaplanowanaTrasa.PobierzNastepnyPunkt();
                if (nastepnyCel == null) return 0;

                double dystans = Math.Sqrt(Math.Pow(nastepnyCel.X - AktualnaPozycja.X, 2) +
                                           Math.Pow(nastepnyCel.Y - AktualnaPozycja.Y, 2));

                float predkoscNaSekunde = 1.0f * 20;
                return (int)(dystans / predkoscNaSekunde);
            }
        }

        public Pojazd()
        {
            ZaplanowanaTrasa = new Trasa();
        }

        public Pojazd(string id, string nazwa, PunktMapy pozycjaStartowa) : this()
        {
            Id = id;
            Nazwa = nazwa;
            AktualnaPozycja = pozycjaStartowa;
            Status = StatusPojazdu.Dostepny;
        }

        public void RuchKrok()
        {
            if (Status != StatusPojazdu.WTrasie) return;

            PunktMapy nastepnyCel = ZaplanowanaTrasa.PobierzNastepnyPunkt();
            if (nastepnyCel == null)
            {
                Status = StatusPojazdu.Dostepny;
                return;
            }

            float predkosc = 1.0f;

            double dystans = Math.Sqrt(Math.Pow(nastepnyCel.X - AktualnaPozycja.X, 2) +
                                       Math.Pow(nastepnyCel.Y - AktualnaPozycja.Y, 2));

            if (dystans <= predkosc)
            {
                AktualnaPozycja = nastepnyCel;
                ZaplanowanaTrasa.UsunOsiagnietyPunkt();

                if (ZaplanowanaTrasa.LiczbaPunktow == 0)
                {
                    Status = StatusPojazdu.Dostepny;
                }
            }
            else
            {
                float stosunek = (float)(predkosc / dystans);
                float nowyX = AktualnaPozycja.X + (nastepnyCel.X - AktualnaPozycja.X) * stosunek;
                float nowyY = AktualnaPozycja.Y + (nastepnyCel.Y - AktualnaPozycja.Y) * stosunek;

                AktualnaPozycja = new PunktMapy(nowyX, nowyY);
            }
        }

        public void UstawNowaTrase(PunktMapy start, PunktMapy koniec)
        {
            ZaplanowanaTrasa.Wyczysc();
            if (start != null)
            {
                AktualnaPozycja = start;
            }
            ZaplanowanaTrasa.DodajPunkt(koniec);
            Status = StatusPojazdu.WTrasie;
        }
    }
}
