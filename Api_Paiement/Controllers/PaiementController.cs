using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Paiement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaiementController : ControllerBase
    {
        private static List<Paiement> paie = new List<Paiement>
            {
                new Paiement{
                    id=1,
                    montant=45,
                    unitMon="$",
                    motif="Frais académiques",
                    nom="ISHEJA",
                    postn="KABANZA",
                    pren="Doriane"
                },
                new Paiement{
                    id=2,
                    montant=10,
                    unitMon="$",
                    motif="Frais de session",
                    nom="KABANZA",
                    postn="JUSTIN",
                    pren="Justin"
                },
                new Paiement{
                    id=3,
                    montant=80,
                    unitMon="$",
                    motif="Frais dépôt mémoire",
                    nom="ISHEJA",
                    postn="KABANZA",
                    pren="Doriane"
                }
            };
        private readonly ConnexionBD _cnx;
        public PaiementController(ConnexionBD cnx)
        {
            _cnx = cnx;

        }
        [HttpGet]
        public async Task<ActionResult<List<Paiement>>> Get()
        {
            return Ok(await _cnx.paie.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Paiement>> Get(int id)
        {
            var p = await _cnx.paie.FindAsync(id);
            if (p == null)
                return BadRequest("Donnée introuvable");
            return Ok(p);
        }

        [HttpPost]
        public async Task<ActionResult<List<Paiement>>> Ajout(Paiement p)
        {
            _cnx.paie.Add(p);
            await _cnx.SaveChangesAsync();
            return Ok(await _cnx.paie.ToListAsync());
        }

        [HttpPut]
        public async Task<ActionResult<List<Paiement>>> Modifier(Paiement rqt)
        {
            var p = await _cnx.paie.FindAsync(rqt.id);
            if (p == null)
                return BadRequest("Donnée introuvable");
            p.montant = rqt.montant;
            p.unitMon = rqt.unitMon;
            p.motif = rqt.motif;
            p.nom = rqt.nom;
            p.postn = rqt.postn;
            p.pren = rqt.pren;
            await _cnx.SaveChangesAsync();
            return Ok(await _cnx.paie.ToListAsync());
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<List<Paiement>>> Supprimer(int id)
        {
            var p = await _cnx.paie.FindAsync(id);
            if (p == null)
                return BadRequest("Donnée introuvable");
            _cnx.paie.Remove(p);
            await _cnx.SaveChangesAsync();
            return Ok(await _cnx.paie.ToListAsync());
        }
    }
}
