using System;
using Core.DAO;
using Core.Models;


    namespace Core.Services
    {
        public class KupovinaService
        {
            private readonly KupovinaDAO _kupovinaDAO;
            private readonly PosetilacDAO _posetilacDAO;
            private readonly KnjigaDAO _knjigaDAO;

            public KupovinaService(KupovinaDAO kupovinaDAO,PosetilacDAO posetilacDAO,KnjigaDAO knjigaDAO)
            {
                _kupovinaDAO = kupovinaDAO;
                _posetilacDAO = posetilacDAO;
                _knjigaDAO = knjigaDAO;
            }

            public string? DodajKupovinu(Kupovina kupovina)
            {
                string? greska = ProveriUnos(kupovina);

                if (greska != null) return greska;

                Kupovina? postojeca = _kupovinaDAO.GetAllKupovine().Find(k => 
                 k.PosetilacBrojClanskeKarte == kupovina.PosetilacBrojClanskeKarte &&
                 k.KnjigaISBN == kupovina.KnjigaISBN &&
                 k.DatumKupovine == kupovina.DatumKupovine);

                if (postojeca != null)
                  return "Kupovina vec postoji.";


            Posetilac? posetilac = _posetilacDAO.GetAllPosetioci().Find(p => p.BrojClanskeKarte == kupovina.PosetilacBrojClanskeKarte);

            Knjiga? knjiga = _knjigaDAO.GetKnjigaByIsbn(kupovina.KnjigaISBN);

            if (posetilac == null || knjiga == null)
                return "Posetilac ili knjiga ne postoje.";

            kupovina.Posetilac = posetilac;
            kupovina.Knjiga = knjiga;

            _kupovinaDAO.DodajKupovinu(kupovina);

            posetilac.SpisakKupljenihKnjiga.Add(kupovina);

            if (!knjiga.PosetiociKojiSuKupili.Any(p =>
                p.BrojClanskeKarte == posetilac.BrojClanskeKarte))
            {
                knjiga.PosetiociKojiSuKupili.Add(posetilac);
            }

            return null;
            }

            public string? IzmeniKupovinu(Kupovina kupovina)
            {
                string? greska = ProveriUnos(kupovina);

                if (greska != null) return greska;

                Kupovina? postojeca = _kupovinaDAO.GetAllKupovine().Find(k =>
                  k.PosetilacBrojClanskeKarte == kupovina.PosetilacBrojClanskeKarte &&
                  k.KnjigaISBN == kupovina.KnjigaISBN &&
                  k.DatumKupovine == kupovina.DatumKupovine);

                if (postojeca == null) return "Kupovina ne postoji.";

                if (_kupovinaDAO.IzmeniKupovinu(kupovina) == null)
                    return "Izmena kupovine nije uspela.";

                return null;
            }

        public bool UkloniKupovinu(string brojClanskeKarte, string isbn, DateOnly datumKupovine)
        {
            Kupovina? kupovina = _kupovinaDAO.GetAllKupovine().Find(k =>
                k.PosetilacBrojClanskeKarte == brojClanskeKarte &&
                k.KnjigaISBN == isbn &&
                k.DatumKupovine == datumKupovine);

            if (kupovina == null)
                return false;

            Posetilac? posetilac = kupovina.Posetilac;
            Knjiga? knjiga = kupovina.Knjiga;

            if (posetilac == null || knjiga == null)
                return false;

            if (_kupovinaDAO.UkloniKupovinu(brojClanskeKarte, isbn, datumKupovine) == null)
                return false;

            posetilac.SpisakKupljenihKnjiga.Remove(kupovina);

            bool imaJosKupovina = posetilac.SpisakKupljenihKnjiga.Exists(k => k.KnjigaISBN == isbn);

            if (!imaJosKupovina)
            {
                knjiga.PosetiociKojiSuKupili.Remove(posetilac);
                _posetilacDAO.DodajKnjiguNaListuZelja(brojClanskeKarte,isbn,_knjigaDAO);

                if (!knjiga.PosetiociNaListiZelja.Any(p =>
                    p.BrojClanskeKarte == brojClanskeKarte))
                {
                    knjiga.PosetiociNaListiZelja.Add(posetilac);
                }
            }

            _posetilacDAO.SacuvajPromene();

            return true;
        }

        private string? ProveriUnos(Kupovina kupovina)
            {
                if (string.IsNullOrWhiteSpace(kupovina.PosetilacBrojClanskeKarte))
                    return "Broj clanske karte je obavezan.";

                if (string.IsNullOrWhiteSpace(kupovina.KnjigaISBN))
                    return "ISBN knjige je obavezan.";

                bool posetilacPostoji = _posetilacDAO.GetAllPosetioci().Exists(p =>
                        p.BrojClanskeKarte == kupovina.PosetilacBrojClanskeKarte);

                if (!posetilacPostoji)
                    return "Posetilac ne postoji.";

                bool knjigaPostoji = _knjigaDAO.GetAllKnjige().Exists(k => k.ISBN == kupovina.KnjigaISBN);

                if (!knjigaPostoji)
                    return "Knjiga ne postoji.";

                if (kupovina.DatumKupovine > DateOnly.FromDateTime(DateTime.Today))
                    return "Datum kupovine nije ispravan (>trenutni).";

                if (kupovina.Ocena < 1 || kupovina.Ocena > 5)
                    return "Ocena mora biti izmedju 1 i 5.";

                return null;
            }

        public void PoveziPodatke()
        {
            foreach (Posetilac posetilac in _posetilacDAO.GetAllPosetioci())
                posetilac.SpisakKupljenihKnjiga.Clear();

            foreach (Knjiga knjiga in _knjigaDAO.GetAllKnjige())
                knjiga.PosetiociKojiSuKupili.Clear();

            foreach (Kupovina kupovina in _kupovinaDAO.GetAllKupovine())
            {
                Posetilac? posetilac = _posetilacDAO.GetAllPosetioci()
                    .Find(p => p.BrojClanskeKarte == kupovina.PosetilacBrojClanskeKarte);

                Knjiga? knjiga = _knjigaDAO.GetKnjigaByIsbn(kupovina.KnjigaISBN);

                if (posetilac == null || knjiga == null)
                    continue;

                kupovina.Posetilac = posetilac;
                kupovina.Knjiga = knjiga;

                posetilac.SpisakKupljenihKnjiga.Add(kupovina);

                if (!knjiga.PosetiociKojiSuKupili.Any(p =>
                    p.BrojClanskeKarte == posetilac.BrojClanskeKarte))
                {
                    knjiga.PosetiociKojiSuKupili.Add(posetilac);
                }
            }
        }
    }
    }


