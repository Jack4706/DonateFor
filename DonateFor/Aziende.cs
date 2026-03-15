using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonateFor
{
    class Aziende
    {
        public List<Progetti> Progetti { get; set; }

        public Aziende(string nome)
        {
            Progetti = new List<Progetti>();
        }

        public double TotaleFinanziamenti()
        {
            double totale = 0;

            foreach (Progetti p in Progetti)
            {
                totale += p.TotaleDonazioni();
            }

            return totale;
        }

        public List<Progetti> ProgettiFinanziati()
        {
            List<Progetti> lista = new List<Progetti>();

            foreach (Progetti p in Progetti)
            {
                if (p.Finanziato())
                {
                    lista.Add(p);
                }
            }

            return lista;
        }

        public Progetti ProgettoConPiuDonazioni()
        {
            Progetti max = null;
            int maxDonazioni = 0;

            foreach (Progetti p in Progetti)
            {
                if (p.Donazioni.Count > maxDonazioni)
                {
                    maxDonazioni = p.Donazioni.Count;
                    max = p;
                }
            }

            return max;
        }
    }
}
