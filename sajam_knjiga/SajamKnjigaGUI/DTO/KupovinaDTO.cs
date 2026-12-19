
using Core.Models;

namespace SajamKnjigaGUI.DTO
{
    public class KupovinaDTO
    {
        public string NazivKnjige { get; set; }
        public string ISBN { get; set; }
        public DateOnly DatumKupovine { get; set; }
        public double Cena { get; set; }
        public int Ocena { get; set; }
        public string Komentar { get; set; }

        public KupovinaDTO(Kupovina kupovina, Knjiga knjiga)
        {
            NazivKnjige = knjiga.Naziv;
            ISBN = kupovina.KnjigaISBN;
            DatumKupovine = kupovina.DatumKupovine;
            Cena = knjiga.Cena;
            Ocena = kupovina.Ocena;
            Komentar = kupovina.Komentar;
        }
    }
}
