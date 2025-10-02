using Delab.AccesData.Data;
using Delab.Shared.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Delab.Backend.Controllers;

    [Route("api/[controller]")]
    [ApiController]
    public class CitiesController : ControllerBase
    {

    private readonly DataContext _context;

    public CitiesController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<City>>> GetElements()
    {
        try
        {
            var listItem = await _context.Cities.OrderBy(x => x.Name).ToListAsync();
            if (listItem == null || !listItem.Any())
            {
                return NotFound("No countries found.");
            }
            return Ok(listItem);
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<City>> GetElement(int id)
    {
        try
        {
            var ItemModel = await _context.Cities.FindAsync(id);
            //var IdCountry2 = await _context.Countries.FirstOrDefaultAsync(x=> x.CountryId == id);
            //var listCountry = await _context.Countries.Where(x => x.CountryId == id).FirstOrDefaultAsync();
            return Ok(ItemModel);
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }

    }

    [HttpPost]
    public async Task<ActionResult> PostElement([FromBody] City modelo)
    {
        try
        {
            if (modelo == null)
            {
                return BadRequest("Element cannot be null.");
            }
            _context.Cities.Add(modelo);
            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (DbUpdateException dbEx)
        {
            if (dbEx.InnerException!.Message.Contains("duplicate"))
            {
                return BadRequest("Ya existe un registro con el mismo nombre");
            }
            else
            {
                return BadRequest(dbEx.InnerException.Message);
            }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    public async Task<ActionResult<Country>> PutElement(City modelo)
    {
        try
        {
            var UpdateModel = await _context.Cities.FirstOrDefaultAsync(x => x.CityId == modelo.CityId);
            if (UpdateModel == null)
            {
                return NotFound("Country not found.");
            }

            UpdateModel.Name = modelo.Name;
            UpdateModel.StateId = modelo.StateId;

            _context.Cities.Update(UpdateModel);
            await _context.SaveChangesAsync();

            return Ok(UpdateModel);
        }
        catch (DbUpdateException dbEx)
        {
            if (dbEx.InnerException!.Message.Contains("duplicate"))
            {
                return BadRequest("Ya existe un registro con el mismo nombre");
            }
            else
            {
                return BadRequest(dbEx.InnerException.Message);
            }
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteElement(int id)
    {
        try
        {
            var DataRemove = await _context.Cities.FindAsync(id);
            if (DataRemove == null)
            {
                return BadRequest("No se encontro el registro para borrar");
            }

            _context.Cities.Remove(DataRemove);
            await _context.SaveChangesAsync();
            return Ok();
        }
        catch (DbUpdateException dbEx)
        {
            if (dbEx.InnerException!.Message.Contains("REFERENCE"))
            {
                return BadRequest("No se puede eliminar el registro por que tiene datos relacionados");
            }
            else
            {
                return BadRequest(dbEx.InnerException.Message);
            }
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }

    }

}

