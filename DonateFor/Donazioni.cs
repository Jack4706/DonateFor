using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonateFor
{
    class Donazioni
    {
        public double Importo { get; set; }
        public DateTime Data { get; set; }
        public Donatori Donatore { get; set; }
        public Progetti Progetto { get; set; }

        public Donazioni(Donatori donatore, Progetti progetto, double importo)
        {
            
            Donatore = donatore;
            Progetto = progetto;          
            Importo = importo;          
            Data = DateTime.Now;
 
        }

    }
}
