using Core.DAO;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Services
{
    public class KnjigaService
    {
        private readonly KnjigaDAO _knjigaDAO;
        private readonly AutorKnjigaDAO _autorKnjigaDAO;
        private readonly IzdavacDAO _izdavacDAO;
        private readonly KupovinaDAO _kupovinaDAO;
        private readonly PosetilacDAO _posetilacDAO;

        public KnjigaService(KnjigaDAO knjigaDAO, AutorKnjigaDAO autorKnjigaDAO, IzdavacDAO izdavacDAO, KupovinaDAO kupovinaDAO, PosetilacDAO posetilacDAO)
        {
            _knjigaDAO = knjigaDAO;
            _autorKnjigaDAO = autorKnjigaDAO;
            _izdavacDAO = izdavacDAO;
            _kupovinaDAO = kupovinaDAO;
            _posetilacDAO = posetilacDAO;
        }

        public List<Knjiga> GetAllKnjige()
        {
            return _knjigaDAO.GetAllKnjige(); 
        }

        public Knjiga? GetKnjigaByIsbn(string isbn)
        {
            return _knjigaDAO.GetKnjigaByIsbn(isbn);
        }

        public bool PostojiIzdavac(int sifra)
        {
            return _izdavacDAO.GetAllIzdavaci().Exists(i => i.Sifra == sifra);
        }

        public bool PostojeIzdavaci()
        {
            return _izdavacDAO.GetAllIzdavaci().Count > 0;
        }

        public bool DodajKnjigu(Knjiga knjiga, out string poruka)
        {
            if (string.IsNullOrWhiteSpace(knjiga.ISBN))
            {
                poruka = "ISBN ne sme da bude prazan.";
                return false;
            }

            if (!PostojiIzdavac(knjiga.IzdavacSifra)){
                poruka = "Izdavac ne postoji.";
                return false;
            }

            if(_knjigaDAO.DodajKnjigu(knjiga) == null)
            {
                poruka = "Knjiga sa tim ISBN-om vec postoji.";
                return false;
            }

            poruka = "Knjiga je uspesno dodata.";
            return true;
        }

        public bool IzmeniKnjigu(Knjiga knjiga, out string poruka)
        {
            if (!PostojiIzdavac(knjiga.IzdavacSifra))
            {
                poruka = "Izdavac ne postoji.";
                return false;
            }

            if(_knjigaDAO.IzmeniKnjigu(knjiga) == null)
            {
                poruka = "Izmena nije uspesna.";
                return false;
            }

            poruka = "Knjiga je uspesno izmenjena.";
            return true;
        }


        public bool ObrisiKnjigu(string isbn, out string poruka)
        {
            Knjiga? knjiga = _knjigaDAO.GetKnjigaByIsbn(isbn);

            if (knjiga == null)
            {
                poruka = "Knjiga nije pronadjena.";
                return false;
            }

            // 1. Uklanjamo knjigu iz lista autora
            foreach (Autor autor in knjiga.Autori)
            {
                autor.Knjige.Remove(knjiga);
            }

            // 2. Uklanjamo knjigu iz lista zelja svih posetilaca
            foreach (Posetilac posetilac in _posetilacDAO.GetAllPosetioci())
            {
                posetilac.ListaZelja.RemoveAll(k => k.ISBN == isbn);
            }

            // 3. Uklanjamo kupovine koje se odnose na knjigu
            List<Kupovina> kupovine = _kupovinaDAO.GetAllKupovine()
                .Where(k => k.KnjigaISBN == isbn)
                .ToList();

            foreach (Kupovina kupovina in kupovine)
            {
                _kupovinaDAO.UkloniKupovinu(
                    kupovina.PosetilacBrojClanskeKarte,
                    kupovina.KnjigaISBN,
                    kupovina.DatumKupovine);
            }

            // 4. Uklanjamo knjigu iz liste knjiga izdavaca
            knjiga.Izdavac?.SpisakKnjiga.Remove(knjiga);

            // 5. Uklanjamo veze autora i knjige
            _autorKnjigaDAO.UkloniVezeKnjige(isbn);

            // 6. Brisemo knjigu iz sistema
            _knjigaDAO.UkloniKnjigu(isbn);

            poruka = "Knjiga je uspesno obrisana.";
            return true;
        }

    }
}
