using System;
using Core.DAO;
using Core.Models;

namespace Core.Services
{
    public class IzdavacService
    {
        private readonly IzdavacDAO _izdavacDAO;
        private readonly AutorDAO _autorDAO;

        private readonly KnjigaDAO _knjigaDAO;

        public IzdavacService(IzdavacDAO izdavacDAO,AutorDAO autorDAO, KnjigaDAO knjigaDAO)
        {
            _izdavacDAO = izdavacDAO;
            _autorDAO = autorDAO;
            _knjigaDAO = knjigaDAO;
        }

        public string? DodajIzdavaca(Izdavac izdavac)
        {
            string? greska = ProveriUnos(izdavac);
            if (greska != null) return greska;


            _izdavacDAO.DodajIzdavaca(izdavac);

            return null;
        }

        public string? IzmeniIzdavaca(Izdavac izdavac)
        {
            string? greska = ProveriUnos(izdavac);

            if (greska != null) return greska;

            Izdavac? postojeci = _izdavacDAO.GetAllIzdavaci().Find(i => i.Sifra == izdavac.Sifra);

            if (postojeci == null)
               return "Izdavac ne postoji.";

            if (_izdavacDAO.IzmeniIzdavaca(izdavac) == null)
               return "Izmena izdavaca nije uspela.";

            return null;
        }


        public bool UkloniIzdavaca(int sifra)
        {
            Izdavac? izdavac = _izdavacDAO.GetAllIzdavaci()
                .Find(i => i.Sifra == sifra);

            if (izdavac == null)
                return false;

            if (izdavac.SpisakKnjiga.Count > 0)
                return false;

            return _izdavacDAO.UkloniIzdavaca(sifra) != null;
        }


        private string? ProveriUnos(Izdavac izdavac)
        {
            if (string.IsNullOrWhiteSpace(izdavac.Naziv))
               return "Naziv izdavaca je obavezan.";

            Autor? sef = _autorDAO.GetAutorById(izdavac.SefID);

            if (sef == null)
               return "Autor koji je sef izdavaca ne postoji.";

           

            if (sef.GodineIskustva < 5)
                return "Sef izdavaca mora imati najmanje 5 godina iskustva.";

            return null;
        }

        public void PoveziPodatke()
        {
            foreach (Izdavac izdavac in _izdavacDAO.GetAllIzdavaci())
            {
                izdavac.SefIzdavaca = _autorDAO.GetAutorById(izdavac.SefID);

                izdavac.SpisakKnjiga.Clear();
                izdavac.SpisakAutora.Clear();
            }

            foreach (Knjiga knjiga in _knjigaDAO.GetAllKnjige())
            {
                Izdavac? izdavac = _izdavacDAO.GetAllIzdavaci()
                    .Find(i => i.Sifra == knjiga.IzdavacSifra);

                if (izdavac == null)
                    continue;

                knjiga.Izdavac = izdavac;
                izdavac.SpisakKnjiga.Add(knjiga);

                foreach (Autor autor in knjiga.Autori)
                {
                    if (!izdavac.SpisakAutora.Any(a => a.Id == autor.Id))
                        izdavac.SpisakAutora.Add(autor);
                }
            }
        }
    }
}

