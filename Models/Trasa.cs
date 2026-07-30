using System.Collections.Generic;

namespace CityFleet.Models
{
    public class Trasa
    {
        public Queue<PunktMapy> Punkty { get; private set; } = new Queue<PunktMapy>();

        public void DodajPunkt(PunktMapy punkt)
        {
            Punkty.Enqueue(punkt);
        }

        public PunktMapy PobierzNastepnyPunkt()
        {
            return Punkty.Count > 0 ? Punkty.Peek() : null;
        }

        public void UsunOsiagnietyPunkt()
        {
            if (Punkty.Count > 0)
            {
                Punkty.Dequeue();
            }
        }

        public int LiczbaPunktow => Punkty.Count;

        public void Wyczysc()
        {
            Punkty.Clear();
        }
    }
}
