using Core.DAO;
using Core.Models;
using System;
using System.Linq;
using System.Collections.Generic;


namespace Core.Services
    {
        public class PosetilacService
        {
            private readonly PosetilacDAO _dao;

            private readonly KupovinaDAO _kupovinaDAO;
            private readonly KnjigaDAO _knjigaDAO;


        public PosetilacService(PosetilacDAO DAO, KupovinaDAO kupovinaDAO, KnjigaDAO knjigaDAO)
            {
              _dao = DAO;
            _kupovinaDAO = kupovinaDAO;
            _knjigaDAO = knjigaDAO;
        }

        public string? DodajPosetioca(Posetilac posetilac)
        {
            string? greska = ProveriUnos(posetilac);

            if (greska != null)
                return greska;

            if (_dao.GetAllPosetioci().Any(p =>
                p.BrojClanskeKarte == posetilac.BrojClanskeKarte))
            {
                return "Posetilac sa tim brojem članske karte već postoji.";
            }

            _dao.DodajPosetioca(posetilac);

            return null;
        }

        public string? IzmeniPosetioca(string brojClanske, Posetilac posetilac)
            {
               string? greska = ProveriUnos(posetilac);

               if (greska != null) return greska;

               Posetilac? postojeci = _dao.GetAllPosetioci().Find(p => p.BrojClanskeKarte == brojClanske);

                if (postojeci == null)
                 return "Posetilac ne postoji.";
                 posetilac.BrojClanskeKarte = brojClanske;

                if (_dao.IzmeniPosetioca(posetilac) == null)
                 return "Izmena posetioca neuspesna.";
                 return null;

            }

        public bool UkloniPosetioca(string brojClanskeK)
        {
            Posetilac? posetilac = _dao.GetAllPosetioci()
                .Find(p => p.BrojClanskeKarte == brojClanskeK);

            if (posetilac == null)
                return false;

            List<Kupovina> kupovine = _kupovinaDAO.GetAllKupovine().Where(k => k.PosetilacBrojClanskeKarte == brojClanskeK).ToList();

            foreach (Kupovina kupovina in kupovine)
            {
                _kupovinaDAO.UkloniKupovinu(
                    kupovina.PosetilacBrojClanskeKarte,
                    kupovina.KnjigaISBN,
                    kupovina.DatumKupovine);
            }

            posetilac.SpisakKupljenihKnjiga.Clear();


            foreach (Knjiga knjiga in _knjigaDAO.GetAllKnjige())
            {
                knjiga.PosetiociKojiSuKupili.Remove(posetilac);
                knjiga.PosetiociNaListiZelja.Remove(posetilac);
            }

            return _dao.UkloniPosetioca(brojClanskeK) != null;
        }

        private string? ProveriUnos(Posetilac posetilac)
            {
                if (string.IsNullOrWhiteSpace(posetilac.Ime))
                    return "Ime je obavezno.";

                if (string.IsNullOrWhiteSpace(posetilac.Prezime))
                    return "Prezime je obavezno.";

                if (string.IsNullOrWhiteSpace(posetilac.EMail))
                    return "E-mail je obavezan.";

                int at = posetilac.EMail.IndexOf('@');
                 int dot;

                if (at < 0)
                dot = -1;
    
                else
                dot = posetilac.EMail.IndexOf('.', at);

               if (at <= 0 || dot == posetilac.EMail.Length - 1 || dot < at + 2)
                    return "E-mail adresa je neispravna.";

               if (posetilac.TrenutnaGodinaClanstva <= 0)
                    return "Godina clanstva je nepostojeca (>0).";

               if (posetilac.DatumRodjenja > DateOnly.FromDateTime(DateTime.Today))
                    return "Datum rodjenja neispravan (>trentni).";

                return null;
            }

        public string? DodajKnjiguNaListuZelja(string brojClanskeKarte, string isbn, KnjigaDAO knjigaDAO)
        {
            bool uspesno = _dao.DodajKnjiguNaListuZelja(brojClanskeKarte, isbn, knjigaDAO);

            if (!uspesno)
                return "Nije moguce dodati knjigu. Provjerite broj clanske karte i ISBN.";

            Posetilac? posetilac = _dao.GetAllPosetioci().Find(p => p.BrojClanskeKarte == brojClanskeKarte);

            Knjiga? knjiga = knjigaDAO.GetKnjigaByIsbn(isbn);

            if (posetilac != null && knjiga != null &&
                !knjiga.PosetiociNaListiZelja.Any(p =>
                    p.BrojClanskeKarte == brojClanskeKarte))
            {
                knjiga.PosetiociNaListiZelja.Add(posetilac);
            }

            return null;
        }

        public void PoveziListuZelja(KnjigaDAO knjigaDAO)
        {
            foreach (Knjiga knjiga in knjigaDAO.GetAllKnjige())
                knjiga.PosetiociNaListiZelja.Clear();

            foreach (Posetilac posetilac in _dao.GetAllPosetioci())
            {
                for (int i = 0; i < posetilac.ListaZelja.Count; i++)
                {
                    string isbn = posetilac.ListaZelja[i].ISBN;

                    Knjiga? knjiga = knjigaDAO.GetKnjigaByIsbn(isbn);

                    if (knjiga == null)
                    {
                        posetilac.ListaZelja.RemoveAt(i);
                        i--;
                        continue;
                    }

                    posetilac.ListaZelja[i] = knjiga;

                    if (!knjiga.PosetiociNaListiZelja.Any(p =>
                        p.BrojClanskeKarte == posetilac.BrojClanskeKarte))
                    {
                        knjiga.PosetiociNaListiZelja.Add(posetilac);
                    }
                }
            }
        }
    }
    }

