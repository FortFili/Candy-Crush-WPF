using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Candy_Crush
{
    internal class Caramella
    {
        private String coloreCaramella;
        private bool bloccata;
        private int punteggio;

        public Caramella(string coloreCaramella)
        {
            this.coloreCaramella = coloreCaramella;
        }

        public void setColoreCaramella(String colore)
        {
            this.coloreCaramella = colore;
        }

        public void setBloccata(bool bloccata)
        {
            this.bloccata = bloccata;
        }

        public void setPunteggio(int punteggio)
        {
            this.punteggio = punteggio;
        }

        public bool getIsBloccata()
        {
            return bloccata;
        }
        public int getPunteggio()
        {
            return punteggio;
        }
        public String getColoreCaramella()
        {
            return this.coloreCaramella;
        }

    }
}
