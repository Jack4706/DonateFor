using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonateFor
{
    class Progetti
    {
        public string Finalità { get; set; }
        public string Beneficiari { get; set; }
        public double FinanziamentoRichiesto { get; set; }
        public DateTime DataChiusura { get; set; }
        public string Ricompensa { get; set; }

        public List<Donazioni> Donazioni { get; set; }

        public Progetti(string finalita, string beneficiari,
                    double finanziamentoRichiesto, DateTime dataChiusura, string ricompensa)
        {
            Finalità = finalita;
            Beneficiari = beneficiari;
            FinanziamentoRichiesto = finanziamentoRichiesto;
            DataChiusura = dataChiusura;
            Ricompensa = ricompensa;

            Donazioni = new List<Donazioni>();
        }

        public void AggiungiDonazione(Donazioni d)
        {
            Donazioni.Add(d);
        }

        public double TotaleDonazioni()
        {
            double totale = 0;

            foreach (Donazioni d in Donazioni)
            {
                totale += d.Importo;
            }

            return totale;
        }

        public double DonazioneMedia()
        {
            if (Donazioni.Count == 0)
                return 0;

            return TotaleDonazioni() / Donazioni.Count;
        }

        // controlla se il progetto ha raggiunto il finanziamento
        public bool Finanziato()
        {
            return TotaleDonazioni() >= FinanziamentoRichiesto;
        }







    }



}
