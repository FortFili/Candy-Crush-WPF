using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Candy_Crush
{
    internal class Griglia
    {
        private int righe;
        private int colonne;
        private string coloreRandom;
        private Caramella[,] caramelle; //dichiarazione della griglia (matrice di caramelle)
        private Random random = new Random();
        private String[] colori = { "rossa", "verde", "viola", "gialla", "blu", "arancione" }; //array che contiene i colori 
        public Griglia(int righe, int colonne)
        {
            this.righe = righe;
            this.colonne = colonne;
            caramelle = new Caramella[righe, colonne];   //crea una matrice che contiene tot righe e colonne
            generaGriglia();
        }
        public void generaGriglia()
        {
            for (int i = 0; i < righe; i++)
            {
                for (int j = 0; j < colonne; j++)
                {
                    int numero = random.Next(0, colori.Length); //estrae un colore casuale dal primo all'ultimo elemento del vettore
                    coloreRandom = colori[numero]; //salva in colore random un colore preso casualmente dall'array
                    caramelle[j, i] = new Caramella(coloreRandom); //costruisce una caramella e la mette nella matrice 
                }
            }
        }

        //metodo che ritorna un oggetto caramella attraverso la quale è possibile visualizzare
        //tutte le caramelle nella matrice in GUI
        public Caramella getCaramella(int r, int c)
        {
            return caramelle[r, c];
        }
    }
}
