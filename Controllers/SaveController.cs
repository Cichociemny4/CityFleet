using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using CityFleet.Models;

namespace CityFleet.Controllers
{
    internal class SaveController
    {
        private readonly string _sciezkaPliku = "cityfleet_data.json";

        
        public class StanAplikacji
        {
            public List<Pojazd> Pojazdy { get; set; } = new List<Pojazd>();
            public List<Zlecenie> Zlecenia { get; set; } = new List<Zlecenie>();
        }

        
        public bool ZapiszDane(List<Pojazd> pojazdy, List<Zlecenie> zlecenia)
        {
            try
            {
                var stan = new StanAplikacji
                {
                    Pojazdy = pojazdy,
                    Zlecenia = zlecenia
                };

                var opcje = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(stan, opcje);

                File.WriteAllText(_sciezkaPliku, jsonString);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Błąd autozapisu JSON: {ex.Message}");
                return false;
            }
        }

        
        public (List<Pojazd> pojazdy, List<Zlecenie> zlecenia) WczytajDane()
        {
            try
            {
                if (!File.Exists(_sciezkaPliku))
                {
                    return (new List<Pojazd>(), new List<Zlecenie>());
                }

                string jsonString = File.ReadAllText(_sciezkaPliku);
                var stan = JsonSerializer.Deserialize<StanAplikacji>(jsonString);

                if (stan != null)
                {
                    
                    return (stan.Pojazdy ?? new List<Pojazd>(), stan.Zlecenia ?? new List<Zlecenie>());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Błąd odczytu JSON (plik zostanie nadpisany nowym): {ex.Message}");
            }

            return (new List<Pojazd>(), new List<Zlecenie>());
        }
    }
}