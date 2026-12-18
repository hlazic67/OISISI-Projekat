using Core.Models;
using System;
using System.ComponentModel;

namespace SajamKnjigaGUI.DTO
{
    public class AutorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _ime = "";
        public string Ime
        {
            get
            {
                return _ime;
            }
            set
            {
                if (value != _ime)
                {
                    _ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }

        private string _prezime = "";
        public string Prezime
        {
            get
            {
                return _prezime;
            }
            set
            {
                if (value != _prezime)
                {
                    _prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private DateOnly _datumRodjenja;
        public DateOnly DatumRodjenja
        {
            get
            {
                return _datumRodjenja;
            }
            set
            {
                if (value != _datumRodjenja)
                {
                    _datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private string _telefon = "";
        public string Telefon
        {
            get
            {
                return _telefon;
            }
            set
            {
                if (value != _telefon)
                {
                    _telefon = value;
                    OnPropertyChanged("Telefon");
                }
            }
        }

        private string _email = "";
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                if (value != _email)
                {
                    _email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        private string _brojLicneKarte = "";
        public string BrojLicneKarte
        {
            get
            {
                return _brojLicneKarte;
            }
            set
            {
                if (value != _brojLicneKarte)
                {
                    _brojLicneKarte = value;
                    OnPropertyChanged("BrojLicneKarte");
                }
            }
        }

        private int _godineIskustva;
        public int GodineIskustva
        {
            get
            {
                return _godineIskustva;
            }
            set
            {
                if (value != _godineIskustva)
                {
                    _godineIskustva = value;
                    OnPropertyChanged("GodineIskustva");
                }
            }
        }

        public string AdresaTekst { get; set; } = "";

        public AutorDTO() { }

        public AutorDTO(Autor autor)
        {
            Id = autor.Id;
            Ime = autor.Ime;
            Prezime = autor.Prezime;
            DatumRodjenja = autor.DatumRodjenja;
            Telefon = autor.Telefon;
            Email = autor.Email;
            BrojLicneKarte = autor.BrojLicneKarte;
            GodineIskustva = autor.GodineIskustva;
            AdresaTekst = autor.Adresa != null ? autor.Adresa.ToString() : "";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}