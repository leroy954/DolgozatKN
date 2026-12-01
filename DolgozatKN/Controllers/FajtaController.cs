using DolgozatKN.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mysqlx.Crud;
using DolgozatKN.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DolgozatKN.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FajtaController : ControllerBase
    {
        [HttpGet("GetAll")]
        public IActionResult GetFajta()
        {
            try
            {
                using (var context = new Models.PetsContext())
                {
                    var fajtaList = context.Fajta.ToList();
                    return Ok(fajtaList);
                }
            }
            catch (Exception ex)
            {

                return StatusCode(400, ex.Message);
            }
        }

        [HttpGet("GetById/{id}")]

        public IActionResult GetFajtaById(int id)
        {
            try
            {
                using (var context = new Models.PetsContext())
                {
                    var fajta = context.Fajta.FirstOrDefault(f => f.Id == id);
                    if (fajta == null)
                    {
                        return NotFound("Nincs ilyen azonosítójú kutya");
                    }
                    return Ok(fajta);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }


        [HttpDelete("Delete/{id}")]

        public IActionResult DelById(int id)
        {
            try
            {
                using (var context = new Models.PetsContext())
                {
                    var fajta = context.Fajta.FirstOrDefault(f => f.Id == id);
                    if (fajta == null)
                    {
                        return NotFound("Nincs ilyen azonosítójú kutya");
                    }
                    context.Fajta.Remove(fajta);
                    context.SaveChanges();
                    return Ok("Sikeres törlés");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }
        

        [HttpPost("Add")]

        public IActionResult AddFajta(Fajtum fajta)
        {
            try
            {
                using (var context = new Models.PetsContext())
                {
                    if (true)
                    {
                        context.Fajta.Add(fajta);
                        context.SaveChanges();
                        return Ok("Sikeres hozzáadás");
                    }
                    else
                    {
                        return StatusCode(406, "Nem érkezett adat");
                    }

                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpPut("Update")]

        public async Task<IActionResult> UpdateFajta(Fajtum fajta)
        {
            try
            {
                using (var context = new Models.PetsContext())
                {
                    
                        var existingFajta = await context.Fajta.FirstOrDefaultAsync(f => f.Id == fajta.Id);
                        if (existingFajta == null)
                        {
                            return NotFound("Nincs ilyen azonosítójú kutya");
                        }
                        existingFajta.Megnevezes = fajta.Megnevezes;
                        existingFajta.Szarmazas = fajta.Szarmazas;
                        existingFajta.Kategoria = fajta.Kategoria;
                        existingFajta.Meret = fajta.Meret;
                        existingFajta.Hipoallergen = fajta.Hipoallergen;
                        existingFajta.EletAlso = fajta.EletAlso;
                        existingFajta.EletFelso = fajta.EletFelso;
                        await context.SaveChangesAsync();
                        return Ok("Sikeres módosítás");
                    
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }



    }
}
