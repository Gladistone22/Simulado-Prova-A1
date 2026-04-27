using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CadastroEstudanteApi.Data;
using Microsoft.AspNetCore.Mvc;
using CadastroEstudanteApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CadastroEstudanteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudanteControllers : Controller 
    {
        private readonly AppDbcontext _context;
        public EstudanteControllers(AppDbcontext context)
        {
            _context = context;
        }

        [HttpGet]
public async Task<ActionResult<IEnumerable<Estudante>>> GetEstudantes()
{
    return await _context.Estudante.ToListAsync();
}

[HttpGet("{id}")]
public async Task<ActionResult<Estudante>> GetEstudante(int id)
{
    var estudante = await _context.Estudante.FindAsync(id);

    if (estudante == null) return NotFound();

    return estudante;
}
[HttpPost]
public async Task<ActionResult<Estudante>> PostEstudante(Estudante estudante)
{
    _context.Estudante.Add(estudante);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetEstudante), new { id = estudante.Id }, estudante);
}
// PUT: api/Estudantes/5
[HttpPut("{id}")]
public async Task<IActionResult> PutEstudante(int id, Estudante estudante)
{
    if (id != estudante.Id) return BadRequest();

    _context.Entry(estudante).State = EntityState.Modified;

    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!_context.Estudante.Any(e => e.Id == id)) return NotFound();
        else
            throw;
    }

    return NoContent();
}
// DELETE: api/Estudantes/5
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteEstudante(int id)
{
    var estudante = await _context.Estudante.FindAsync(id);
    if (estudante == null) return NotFound();

    _context.Estudante.Remove(estudante);
    await _context.SaveChangesAsync();

    return NoContent();
}

       
        }
    }
