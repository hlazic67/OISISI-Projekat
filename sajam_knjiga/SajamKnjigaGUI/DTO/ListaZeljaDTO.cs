using Core.Models;
using System.Linq;

namespace SajamKnjigaGUI.DTO
{
    public class ListaZeljaDTO
    {
        public string ISBN { get; set; }
        public string NazivKnjige { get; set; }
        public string Autori { get; set; }
        public string Izdavac { get; set; }
        public double Cena { get; set; }

        public ListaZeljaDTO(Knjiga knjiga)
        {
            ISBN = knjiga.ISBN;
            NazivKnjige = knjiga.Naziv;

            Autori = string.Join(", ",
                knjiga.Autori.Select(a => a.Ime + " " + a.Prezime));

            Izdavac = knjiga.Izdavac?.Naziv ?? "";
            Cena = knjiga.Cena;
        }
    }
}