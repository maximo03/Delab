
using Delab.AccesData.Data;
using Delab.Shared.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Delab.Backend.Controllers;

    [Route("api/states")]
    [ApiController]
    public class StatesController : ControllerBase
    {
    private readonly DataContext _context;

    public StatesController(DataContext context) 
        {
          _context = context;
        }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<State>>> GetElements()
    {
        try
        {
            var listItem = await _context.States.OrderBy(x => x.Name).ToListAsync();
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
    public async Task<ActionResult<State>> GetElement(int id)
    {
        try
        {
            var ItemModel = await _context.States.FindAsync(id);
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
    public async Task<ActionResult> PostElement([FromBody] State modelo)
    {
        try
        {
            if (modelo == null)
            {
                return BadRequest("Element cannot be null.");
            }
            _context.States.Add(modelo);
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
    public async Task<ActionResult<Country>> PutElement(State modelo)
    {
        try
        {
            var UpdateModel = await _context.States.FirstOrDefaultAsync(x => x.CountryId == modelo.CountryId);
            if (UpdateModel == null)
            {
                return NotFound("Country not found.");
            }

            UpdateModel.Name = modelo.Name;
            UpdateModel.CountryId = modelo.CountryId;

            _context.States.Update(UpdateModel);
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
            var DataRemove = await _context.States.FindAsync(id);
            if (DataRemove == null)
            {
                return BadRequest("No se encontro el registro para borrar");
            }

            _context.States.Remove(DataRemove);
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

