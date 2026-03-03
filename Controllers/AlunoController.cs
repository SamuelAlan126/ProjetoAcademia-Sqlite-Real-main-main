using Microsoft.AspNetCore.Mvc;
using AcademiaAPI.Models;
using AcademiaAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace AcademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private readonly AcademiaContext _context;

        public AlunoController(AcademiaContext context)
        {
            _context = context;
        }

        // ✅ GET: lista todos os alunos com seus planos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var alunos = await _context.Alunos
                .Include(static a => a.Plano) // Carrega o plano vinculado
                .ToListAsync();

            return Ok(alunos);
        }

        // ✅ GET por ID: retorna um aluno específico com plano
        [HttpGet("id/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var aluno = await _context.Alunos
                .Include(a => a.Plano)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aluno == null)
                return NotFound();

            return Ok(aluno);
        }

        // ✅ POST: cria um aluno com validação de PlanoId
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Aluno model)
        {
            if (model == null)
                return BadRequest("The data must not be null");

            // add data
            await _context.Alunos.AddAsync(model);

            // commit data on db
            await _context.SaveChangesAsync();

            // return 201 Created
            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        // ✅ PUT: atualiza dados do aluno e valida PlanoId
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Aluno updatedAluno)
        {
            if (updatedAluno == null)
                return BadRequest("Objeto inválido.");

            var aluno = await _context.Alunos
                .Include(a => a.Plano)
                .FirstOrDefaultAsync(a => a.Id == updatedAluno.Id);

            if (aluno == null)
                return NotFound();

            // Atualiza campos simples
            aluno.Nome = updatedAluno.Nome;
            aluno.Email = updatedAluno.Email;
            aluno.Telefone = updatedAluno.Telefone;

            // ✅ Valida PlanoId antes de atualizar
            if (updatedAluno.PlanoId > 0 && updatedAluno.PlanoId != aluno.PlanoId)
            {
                var planoExiste = await _context.Planos.AnyAsync(p => p.Id == updatedAluno.PlanoId);
                if (!planoExiste)
                    return BadRequest($"PlanoId {updatedAluno.PlanoId} não existe.");

                aluno.PlanoId = updatedAluno.PlanoId;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        // ✅ DELETE: remove um aluno pelo ID
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
                return NotFound();

            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
