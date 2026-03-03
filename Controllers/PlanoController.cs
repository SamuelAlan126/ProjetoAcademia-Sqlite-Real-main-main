
using Microsoft.AspNetCore.Mvc;
using AcademiaAPI.Models;
using AcademiaAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanoController : ControllerBase
    {
        private readonly AcademiaContext _context;

        public PlanoController(AcademiaContext context)
        {
            _context = context;
        }

        // GET: lista todos os planos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var planos = await _context.Planos
                .Select(static p => new
                {
                    p.Id,
                    p.Nome,
                    ValorMensal = p.ValorMensal.ToString("F2"), // ✅ Formata com 2 casas decimais
                    p.DuracaoMeses,
                    p.DataInicio,
                    p.DataFim
                })
                .ToListAsync();

            if (planos.Count == 0) 
            {
                _context.Planos.Add(new Plano
                {
                    Nome = "ESSENTIAL",
                    DuracaoMeses = 12,
                    DataInicio = DateTime.Now,
                    DataFim = (DateTime.Now).AddYears(1),
                    ValorMensal = 99 
                });
                _context.Planos.Add(new Plano
                {
                    Nome = "MAX PRO",
                    DuracaoMeses = 12,
                    DataInicio = DateTime.Now,
                    DataFim = (DateTime.Now).AddYears(1),
                    ValorMensal = 129
                });
                _context.Planos.Add(new Plano
                {
                    Nome = "MAX VIP",
                    DuracaoMeses = 12,
                    DataInicio = DateTime.Now,
                    DataFim = (DateTime.Now).AddYears(1),
                    ValorMensal = 189
                });
                await _context.SaveChangesAsync();

                planos = await _context.Planos
               .Select(static p => new
               {
                   p.Id,
                   p.Nome,
                   ValorMensal = p.ValorMensal.ToString("F2"), // ✅ Formata com 2 casas decimais
                   p.DuracaoMeses,
                   p.DataInicio,
                   p.DataFim
               })
               .ToListAsync();
            }

            return Ok(planos);
        }

        // GET por ID: retorna um plano específico
        [HttpGet("id/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var plano = await _context.Planos.FindAsync(id);
            if (plano == null)
                return NotFound();

            return Ok(new
            {
                plano.Id,
                plano.Nome,
                ValorMensal = plano.ValorMensal.ToString("F2"),
                plano.DuracaoMeses,
                plano.DataInicio,
                plano.DataFim
            });
        }

        // POST: cria um plano com validação
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Plano model)
        {
            if (model == null)
                return BadRequest("Dados inválidos.");

            // Validações de negócio
            if (model.ValorMensal <= 0)
                return BadRequest("ValorMensal deve ser maior que zero.");

            if (model.DuracaoMeses <= 0)
                return BadRequest("DuracaoMeses deve ser maior que zero.");

            // Calcula DataFim automaticamente se não informado
            if (model.DataInicio == default)
                model.DataInicio = DateTime.Now;

            if (model.DataFim == default)
                model.DataFim = model.DataInicio.AddMonths(model.DuracaoMeses);

            await _context.Planos.AddAsync(model);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = model.Id }, new
            {
                Mensagem = "Plano criado com sucesso!",
                Plano = new
                {
                    model.Id,
                    model.Nome,
                    ValorMensal = model.ValorMensal.ToString("F2"),
                    model.DuracaoMeses,
                    model.DataInicio,
                    model.DataFim
                }
            });
        }

        // PUT: atualiza um plano existente
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Plano updatedPlano)
        {
            if (updatedPlano == null)
                return BadRequest("Objeto inválido.");

            var plano = await _context.Planos.FindAsync(updatedPlano.Id);
            if (plano == null)
                return NotFound();

            // Atualiza campos com validação
            plano.Nome = updatedPlano.Nome;
            plano.ValorMensal = updatedPlano.ValorMensal > 0 ? updatedPlano.ValorMensal : plano.ValorMensal;
            plano.DuracaoMeses = updatedPlano.DuracaoMeses > 0 ? updatedPlano.DuracaoMeses : plano.DuracaoMeses;

            // Recalcula DataFim se DuracaoMeses mudou
            if (updatedPlano.DuracaoMeses > 0)
                plano.DataFim = plano.DataInicio.AddMonths(plano.DuracaoMeses);

            await _context.SaveChangesAsync();

            return Ok();
        }

        // DELETE: remove um plano pelo ID
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var plano = await _context.Planos.FindAsync(id);
            if (plano == null)
                return NotFound();

            _context.Planos.Remove(plano);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
 