using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MintaremekAPI.Models;

namespace MintaremekAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoforController : ControllerBase
    {

        private FlottaContext _context;

        public SoforController(FlottaContext context) {
            _context = context;
        }


        [Authorize(Roles="Admin")]

        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await _context.Sofors.ToListAsync();

                return StatusCode(200, new { Message = "Sikeres kérés", Obj = users });

            }


            catch (Exception ex) {
                return StatusCode(500, new { Message = ex.Message });
            }
        }



        [HttpGet("GetById")]

        public async Task<IActionResult> GetById([FromQuery] int id)
        {
            try
            {
                var foundOne =await _context.Sofors.FirstOrDefaultAsync(sofor => sofor.Id == id);

                if (foundOne is null) {
                    return StatusCode(404, $"Hiányzó azonosító {id}");
                }

                else
                {
                    return Ok(foundOne);

                }
            }

            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }


        //Feltudtam vinni egy adatot, de a DTO létrehozása után nem futott le. 
        [HttpPost]

        public IActionResult Post(Sofor sofor)
        {
            try
            {
                if (sofor is null) {
                    return BadRequest("Hiányzó adatok");
                }

                else
                {

                     _context.Sofors.Add(sofor);

                     _context.SaveChanges();

                    return StatusCode(200, new { Message = "Sikeres rögzités", Obj=sofor});

                }

            }

            catch (Exception ex) {
                return StatusCode(500, new { Message = ex.Message });
            }
        }



        /*
         PUT: api/Sofor/id
Meglévő sofőr adatait módosítja. A Sofor objektumot a kérés törzsében kapja. Az azonosítót külön is megkapja a kérésben.
Ha a kapott id és a Sofor id eltérő, akkor 400-as válasz és “Eltérő azonosító” üzenetet küldjön.
Ha nincs megfelelő azonosítójú Sofor objektum, akkor 404 státuszkóddal és “Hiányzó azonosító id” üzenettel térjen vissza, ahol az id helyen a keresett azonosító szerepel.
Sikeres módosítás esetén 200-as státuszkóddal és “Sikeres módosítás” üzenettel tér vissza.
Hiba esetén 500-as státuszkóddal és a hiba okára utaló üzenettel 

         */

        [HttpPut]
        public async Task<IActionResult> Put(Sofor sofor, int id)
        {
            try
            {
                if (sofor.Id != id) {
                    return BadRequest("Eltérő azonosító");
                }

                else
                {
                    var keresett =await  _context.Sofors.FirstOrDefaultAsync(sofor => sofor.Id == id);

                    if (keresett is null) {
                        return StatusCode(404, new { Message = $"Hiányzó azonosító {id}" });
                    }

                    else
                    {
                        _context.ChangeTracker.Clear();

                        _context.Update(sofor);

                        _context.SaveChanges();

                        return StatusCode(200, new {Message="Sikeres módosítás", Obj=sofor});

                    }

                }

            }

            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }



        

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var adott =await _context.Sofors.AsNoTracking().FirstOrDefaultAsync(sofor => sofor.Id==id);
                if (adott is null) {
                    return NotFound($"Hiányzó azonosító {id}");
                }

                else
                {
                    _context.Sofors.Remove(adott);
                    await _context.SaveChangesAsync();
                    return StatusCode(200, new {Message = "Sikeres törlés"});    

                }

            }

            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }



        /*
         GET: api/Sofor/Kikuldetesek/id
 Adott azonosítójú sofőr kiküldetéseit adja vissza, az id a keresett sofőr azonosítója. A válaszban csak a sofőr azonosítója, 
        neve,
        a kiküldetés célja és időpontja szerepeljen. A csökkentett adattartalmat külön osztállyal oldja meg!
Ha nincs ilyen sofőr, akkor 404-es státuszkóddal és “Hiányzó azonosító id” üzenettel térjen vissza, ami a keresett id-t tartalmazza.
Hiba esetén 500-as státuszkóddal és a hiba okára utaló üzenettel tér vissza.

         */

        [HttpGet("Kikuldetesek")]


        public async Task<IActionResult> GetKikuldetesek(int id)
        {
            try
            {

                var result = _context.Kikuldottjarmus.
                    Include(k => k.SoforNavigation).
                    Include(k => k.Kikuldetes)
                    .Where(k => k.Sofor == id).
                    Select(Kikuldete => new SoforKikuldetesDTO(Kikuldete.Id, Kikuldete.Name, Kikuldete.Celja, Kikuldete.Kezdes));


                return Ok(result);

                /*
                Saját megoldás:
                
                var sofor = await _context.Sofors.FirstOrDefaultAsync(sofor => sofor.Id == id);

                if (sofor is null) {
                    return StatusCode(404, $"Nincs ilyen azonosító {id}");
                }

                var kikuldottek = _context.Kikuldottjarmus.Where(ki => ki.Sofor == sofor.Id).Select(kuldetes => kuldetes.KikuldetesId).ToList();

                List<SoforKikuldetesDTO> valasz = new List<SoforKikuldetesDTO> { };
                foreach (var elem in kikuldottek) {
                    var adatCsomag = _context.Kikuldetes.FirstOrDefault(kikuldetes => kikuldetes.Id == elem);
                       
                    valasz.Add(new SoforKikuldetesDTO(sofor.Id, sofor.Name, adatCsomag.Celja, adatCsomag.Kezdes));
                }

                return Ok(valasz);
                */

            }

            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);

            }
        
        }

    }
}
