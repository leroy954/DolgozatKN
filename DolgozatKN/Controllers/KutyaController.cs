using DolgozatKN.DTOs;
using DolgozatKN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DolgozatKN.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class KutyaController : ControllerBase
    {
        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            try
            {
                using (var context = new PetsContext())
                {
                    var kutya = context.Kutyas!.FirstOrDefault(k => k.Id == id);
                    if (kutya == null)
                    {
                        return NotFound("Nincs ilyen azonosítójú kutya.");
                    }
                    return Ok(kutya);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, new Kutya { Id = -1, Nev = ex.Message });
            }
        }

        [HttpDelete("DelById")]
        public IActionResult DelById(int id)
        {
            try
            {
                using (var context = new PetsContext())
                {
                    var kutya = context.Kutyas!.FirstOrDefault(k => k.Id == id);
                    if (kutya == null)
                    {
                        return NotFound("Nincs ilyen azonosítójú kutya.");
                    }
                    context.Kutyas!.Remove(kutya);
                    context.SaveChanges();
                    return Ok("Sikeres törlés.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpGet("GetAllDTO")]
        public IActionResult GetAllDTO()
        {
            try
            {
                using (var context = new PetsContext())
                {
                    var lista = context.Kutyas!
                        .Select(k => new KutyaDTO
                        {
                            Id = k.Id,
                            Nev = k.Nev,
                            eletkor = k.Eletkor,
                            fajta = k.Fajta!.Megnevezes,
                            gazdaNev = k.Gazda!.Nev
                        })
                        .ToList();
                    return Ok(lista);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpPost("Add")]
        public IActionResult Add(Kutya? kutya)
        {
            try
            {
                if (kutya == null)
                {
                    return StatusCode(406, "Nem érkezett adat.");
                }
                using (var context = new PetsContext())
                {
                    context.Kutyas!.Add(kutya);
                    context.SaveChanges();
                    return Ok("Sikeres rögzítés.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }
    }
}
