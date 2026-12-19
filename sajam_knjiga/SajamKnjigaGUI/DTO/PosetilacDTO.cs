using Core.Models;
using System;
using System.ComponentModel;
using System.Linq;

namespace SajamKnjigaGUI.DTO
{
    public class PosetilacDTO : INotifyPropertyChanged
    {
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";

        public DateOnly DatumRodjenja { get; set; }

        public string AdresaTekst { get; set; } = "";

        public string KontaktTelefon { get; set; } = "";
        public string EMail { get; set; } = "";

        public string BrojClanskeKarte { get; set; } = "";

        public int TrenutnaGodinaClanstva { get; set; }

        public TStatus Status { get; set; }
        public string StatusTekst
        {
            get
            {
                return Status == TStatus.R ? "Redovan" : "VIP";
            }
        }

        public double ProsecnaOcenaRecenzija { get; set; }

        public string ListaZeljaTekst { get; set; } = "";

        public PosetilacDTO() { }

        public PosetilacDTO(Posetilac posetilac)
        {
            Ime = posetilac.Ime;
            Prezime = posetilac.Prezime;
            DatumRodjenja = posetilac.DatumRodjenja;

            AdresaTekst = posetilac.Adresa != null
                ? posetilac.Adresa.ToString()
                : "";

            KontaktTelefon = posetilac.KontaktTelefon;
            EMail = posetilac.EMail;
            BrojClanskeKarte = posetilac.BrojClanskeKarte;
            TrenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
            Status = posetilac.Status;
            ProsecnaOcenaRecenzija = posetilac.ProsecnaOcenaRecenzija;

            ListaZeljaTekst = string.Join(", ",
                posetilac.ListaZelja.Select(k => k.ISBN));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
