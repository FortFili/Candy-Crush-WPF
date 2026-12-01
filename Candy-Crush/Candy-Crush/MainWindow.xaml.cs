using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Candy_Crush
{
    /// <summary>
    /// Logica di interazione per MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            MenuScelta finestra = new MenuScelta();
            finestra.ShowDialog();
            InitializeComponent();

            generaGrigliaGui();
        }

        public void generaGrigliaGui()
        {
            //GRANDEZZA AREA DI GIOCO 
            int r =10;
            int c = 10;

            //creazione della griglia
            Griglia griglia = new Griglia(r, c);

            // a ogni iterazione viene creato un nuovo pulsante che conterrà una nuova immagine
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    Button btn = new Button();
                    string colore = griglia.getCaramella(i, j).getColoreCaramella();
                    GrigliaDiGioco.Children.Add(btn);

                    Image img = new Image();
                    if (colore == "rossa")
                    {
                        img.Source = new BitmapImage(new Uri("Assets/rossa.png", UriKind.Relative));

                    }
                    else if (colore == "verde")
                    {
                        img.Source = new BitmapImage(new Uri("Assets/verde.png", UriKind.Relative));
                    }
                    else if (colore == "gialla")
                    {
                        img.Source = new BitmapImage(new Uri("Assets/gialla.png", UriKind.Relative));
                    }
                    else if (colore == "blu")
                    {
                        img.Source = new BitmapImage(new Uri("Assets/blu.png", UriKind.Relative));
                    }
                    else if (colore == "viola")
                    {
                        img.Source = new BitmapImage(new Uri("Assets/viola.png", UriKind.Relative));

                    }
                    else if (colore == "arancione")
                    {
                        img.Source = new BitmapImage(new Uri("Assets/arancione.png", UriKind.Relative));

                    }
                    btn.Content = img;  //assegna immagine al bottone 
                }
            }
        }
    }
}
