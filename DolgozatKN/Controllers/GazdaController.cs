using DolgozatKN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DolgozatKN.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class GazdaController : ControllerBase
    {
        [HttpPut("Update")]
        public async Task<IActionResult> Update(Gazdum gazda)
        {
            try
            {
                using (var context = new PetsContext())
                {
                    var existingGazda = await context.Gazda!.FirstOrDefaultAsync(g => g.Id == gazda.Id);
                    if (existingGazda == null)
                    {
                        return NotFound("Nincs ilyen azonosítójú gazda.");
                    }
                    existingGazda.Nev = gazda.Nev;
                    existingGazda.Tel = gazda.Tel;
                    await context.SaveChangesAsync();
                    return Ok("Sikeres módosítás.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }
    }
}
