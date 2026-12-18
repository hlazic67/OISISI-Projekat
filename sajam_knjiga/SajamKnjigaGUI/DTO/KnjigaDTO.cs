using Core.Models;
using System.ComponentModel;
using System.Linq;

namespace SajamKnjigaGUI.DTO
{
    public class KnjigaDTO : INotifyPropertyChanged
    {
        private string _isbn = "";
        public string ISBN
        {
            get
            {
                return _isbn;
            }
            set
            {
                if (value != _isbn)
                {
                    _isbn = value;
                    OnPropertyChanged("ISBN");
                }
            }
        }

        private string _naziv = "";
        public string Naziv
        {
            get
            {
                return _naziv;
            }
            set
            {
                if (value != _naziv)
                {
                    _naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        private string _zanr = "";
        public string Zanr
        {
            get
            {
                return _zanr;
            }
            set
            {
                if (value != _zanr)
                {
                    _zanr = value;
                    OnPropertyChanged("Zanr");
                }
            }
        }

        private int _godinaIzdanja;
        public int GodinaIzdanja
        {
            get
            {
                return _godinaIzdanja;
            }
            set
            {
                if (value != _godinaIzdanja)
                {
                    _godinaIzdanja = value;
                    OnPropertyChanged("GodinaIzdanja");
                }
            }
        }

        private double _cena;
        public double Cena
        {
            get
            {
                return _cena;
            }
            set
            {
                if (value != _cena)
                {
                    _cena = value;
                    OnPropertyChanged("Cena");
                }
            }
        }

        private int _brojStrana;
        public int BrojStrana
        {
            get
            {
                return _brojStrana;
            }
            set
            {
                if (value != _brojStrana)
                {
                    _brojStrana = value;
                    OnPropertyChanged("BrojStrana");
                }
            }
        }

        public int IzdavacSifra { get; set; }
        public string AutoriTekst { get; set; } = "";

        public KnjigaDTO() { }

        public KnjigaDTO(Knjiga knjiga)
        {
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Zanr = knjiga.Zanr;
            GodinaIzdanja = knjiga.GodinaIzdanja;
            Cena = knjiga.Cena;
            BrojStrana = knjiga.BrojStrana;
            IzdavacSifra = knjiga.IzdavacSifra;
            AutoriTekst = string.Join(", ", knjiga.Autori.Select(a => $"{a.Ime} {a.Prezime}"));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
