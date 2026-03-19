using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScoreBoard
{
    internal class Rogzites
    {
        private string nev;
        private int pontszam;
        private DateTime ido;

        public Rogzites(string nev, int pontszam)
        {
            this.nev = nev;
            this.pontszam = pontszam;
            this.ido = DateTime.Now;
        }

        public string Nev
        {
            get => nev;
            set => nev = value;
        }

        public int Pontszam
        {
            get => pontszam;
            set => pontszam = value;
        }

        public DateTime Ido => ido;
    }
}
