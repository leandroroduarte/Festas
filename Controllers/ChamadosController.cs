using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CadastroUsuarios.Data;
using CadastroUsuarios.Models;
using System.Text.Json.Serialization;

namespace CadastroUsuarios.Controllers
{
    public class ChamadoDto
    {
        public int Id { get; set; }
        [JsonPropertyName("cliente_id")]
        public int ClienteId { get; set; }
        [JsonPropertyName("fornecedor_id")]
        public int? FornecedorId { get; set; }
        public DateTime Data { get; set; }
        public string Horario { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? Acompanhamento { get; set; }
        public string? Obs { get; set; }
        public string? Orcamento { get; set; }
        public string? Reajuste { get; set; }
        [JsonPropertyName("obs_reajuste")]
        public string? ObsReajuste { get; set; }
    }

    [Route("api/chamados")]
    [ApiController]
    public class ChamadosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChamadosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Chamado>>> GetChamados()
        {
            return await _context.Chamados
                .OrderByDescending(c => c.Data)
                .ThenByDescending(c => c.Horario)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Chamado>> GetChamado(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado == null) return NotFound();
            return chamado;
        }

        [HttpPost]
        public async Task<ActionResult<Chamado>> PostChamado([FromBody] ChamadoDto chamadoDto)
        {
            try
            {
                var chamado = new Chamado
                {
                    ClienteId = chamadoDto.ClienteId,
                    FornecedorId = chamadoDto.FornecedorId,
                    Data = chamadoDto.Data,
                    Horario = TimeSpan.Parse(chamadoDto.Horario),
                    Status = chamadoDto.Status,
                    Descricao = chamadoDto.Descricao,
                    Acompanhamento = chamadoDto.Acompanhamento,
                    Obs = chamadoDto.Obs,
                    Orcamento = chamadoDto.Orcamento,
                    Reajuste = chamadoDto.Reajuste,
                    ObsReajuste = chamadoDto.ObsReajuste,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Chamados.Add(chamado);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetChamado), new { id = chamado.Id }, chamado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutChamado(int id, [FromBody] ChamadoDto chamadoDto)
        {
            if (id != chamadoDto.Id) return BadRequest();

            try
            {
                var chamado = await _context.Chamados.FindAsync(id);
                if (chamado == null) return NotFound();

                chamado.ClienteId = chamadoDto.ClienteId;
                chamado.FornecedorId = chamadoDto.FornecedorId;
                chamado.Data = chamadoDto.Data;
                chamado.Horario = TimeSpan.Parse(chamadoDto.Horario);
                chamado.Status = chamadoDto.Status;
                chamado.Descricao = chamadoDto.Descricao;
                chamado.Acompanhamento = chamadoDto.Acompanhamento;
                chamado.Obs = chamadoDto.Obs;
                chamado.Orcamento = chamadoDto.Orcamento;
                chamado.Reajuste = chamadoDto.Reajuste;
                chamado.ObsReajuste = chamadoDto.ObsReajuste;
                chamado.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChamado(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado == null) return NotFound();

            _context.Chamados.Remove(chamado);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
