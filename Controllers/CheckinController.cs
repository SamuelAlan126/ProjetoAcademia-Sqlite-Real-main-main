using Microsoft.AspNetCore.Mvc;
using AcademiaAPI.Models;
using AcademiaAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckinController : ControllerBase
    {
        private readonly AcademiaContext _context;

        public CheckinController(AcademiaContext context)
        {
            _context = context;
        }

        // GET: lista todos os check-ins
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var checkins = await _context.Checkins
                .Include(static c => c.Aluno)
                .ThenInclude(static a => a!.Plano)
                .Select(static c => new
                {
                    c.Id,
                    c.AlunoId,
                    c.DataHora,
                    Aluno = c.Aluno == null ? null : new
                    {
                        c.Aluno.Id,
                        c.Aluno.Nome,
                        c.Aluno.Email,
                        c.Aluno.Telefone,
                        Plano = c.Aluno.Plano == null ? null : new
                        {
                            c.Aluno.Plano.Nome,
                            c.Aluno.Plano.DataInicio,
                            c.Aluno.Plano.DataFim
                        }
                    }
                })
                .ToListAsync();

            return Ok(checkins);
        }

        // GET por ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var c = await _context.Checkins
                .Include(x => x.Aluno)
                .ThenInclude(a => a!.Plano)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (c == null) return NotFound();

            return Ok(new
            {
                c.Id,
                c.AlunoId,
                c.DataHora,
                Aluno = c.Aluno == null ? null : new
                {
                    c.Aluno.Nome,
                    Plano = c.Aluno.Plano == null ? null : new
                    {
                        c.Aluno.Plano.Nome,
                        c.Aluno.Plano.DataFim
                    }
                }
            });
        }

        // POST: criar check-in
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Checkin model)
        {
            if (model == null || model.AlunoId <= 0)
                return BadRequest("AlunoId é obrigatório.");

            var aluno = await _context.Alunos
                .Include(a => a.Plano)
                .FirstOrDefaultAsync(a => a.Id == model.AlunoId);

            if (aluno == null)
                return BadRequest($"AlunoId {model.AlunoId} não existe.");

            if (aluno.Plano == null || aluno.Plano.DataFim < DateTime.Now)
                return BadRequest("Plano inativo ou expirado.");

            var hoje = DateTime.Today;
            var jaFezCheckinHoje = await _context.Checkins
                .AnyAsync(c => c.AlunoId == model.AlunoId && c.DataHora.Date == hoje);

            if (jaFezCheckinHoje)
                return BadRequest("Aluno já fez check-in hoje.");

            model.DataHora = DateTime.Now;

            await _context.Checkins.AddAsync(model);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = model.Id }, new
            {
                Mensagem = "Check-in realizado com sucesso!",
                Checkin = new { model.Id, model.AlunoId, model.DataHora }
            });
        }

        // PUT: atualizar check-in
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Checkin updated)
        {
            if (updated == null || updated.Id <= 0)
                return BadRequest("Id do check-in é obrigatório.");

            var checkin = await _context.Checkins.FindAsync(updated.Id);
            if (checkin == null) return NotFound();

            if (updated.AlunoId > 0 && updated.AlunoId != checkin.AlunoId)
            {
                var aluno = await _context.Alunos
                    .Include(a => a.Plano)
                    .FirstOrDefaultAsync(a => a.Id == updated.AlunoId);

                if (aluno == null)
                    return BadRequest($"AlunoId {updated.AlunoId} não existe.");

                if (aluno.Plano == null || aluno.Plano.DataFim < DateTime.Now)
                    return BadRequest("Novo aluno com plano inativo ou expirado.");

                checkin.AlunoId = updated.AlunoId;
            }

            if (updated.DataHora != default)
                checkin.DataHora = updated.DataHora;

            await _context.SaveChangesAsync();
            return Ok(new { Mensagem = "Check-in atualizado.", Checkin = checkin });
        }

        // DELETE: remove um check-in específico
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _context.Checkins.FindAsync(id);
            if (c == null) return NotFound();

            _context.Checkins.Remove(c);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Histórico do aluno (últimos 10)
        [HttpGet("historico/{alunoId:int}")]
        public async Task<IActionResult> Historico(int alunoId)
        {
            var historico = await _context.Checkins
                .Where(c => c.AlunoId == alunoId)
                .OrderByDescending(c => c.DataHora)
                .Take(10)
                .Select(c => new { c.Id, c.DataHora })
                .ToListAsync();

            if (!historico.Any()) return NotFound("Nenhum check-in encontrado para este aluno.");

            return Ok(historico);
        }

        // --- NOVA FUNÇÃO PARA CORRIGIR O BUG DE DELETAR CONTA ---
        // DELETE: Remove TODOS os check-ins de um aluno
        [HttpDelete("limpar-aluno/{alunoId:int}")]
        public async Task<IActionResult> DeleteCheckinsByAluno(int alunoId)
        {
            var checkins = await _context.Checkins
                .Where(c => c.AlunoId == alunoId)
                .ToListAsync();

            if (checkins.Any())
            {
                _context.Checkins.RemoveRange(checkins);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}