using Microsoft.AspNetCore.Mvc;
using Projeto.API.DTO.Request;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;

namespace Projeto.API.Controllers
{
    public class MatriculaController : ControllerBase
    {
        private readonly IMatriculaService _matriculaService;

        public MatriculaController(IMatriculaService matriculaService)
        {
            _matriculaService = matriculaService;
        }
        [HttpPost("api/matricula/adicionar")]
        public IActionResult Adicionar(NovaMatriculaRequest novaMatriculaRequest)
        {
            return Ok();
        }
        [HttpPut("api/matricula/atualizar")]
        public IActionResult Atualizar(AtualizarMatriculaRequest atualizarMatriculaRequest)
        {
            return Ok();
        }
        [HttpDelete("api/matricula/remover/{idMatricula}")]
        public IActionResult Remover(string idMatricula)
        {
            var resultado = _matriculaService.ObterPorId(idMatricula);
            if (resultado is null || !resultado.Any())
            {
                return NotFound("Matrícula não encontrada");
            }
            _matriculaService.Deletar(resultado.First());
            return Ok();
        }
        [HttpGet("api/matricula/obter-todos")]
        public IActionResult ObterTodos()
        {
            var resultado = _matriculaService.ObterTodos();
            if (resultado is null || !resultado.Any())
            {
                return NotFound("Nenhuma matrícula encontrada");
            }
            return Ok(resultado);
        }
        [HttpGet("api/matricula/obter-por-aluno/{idAluno}")]
        public IActionResult ObterPorAluno(int idAluno)
        {
            var resultado = _matriculaService.ObterPorAluno(idAluno);
            if (resultado is null || !resultado.Any())
            {
                return NotFound("Nenhuma matrícula encontrada para o aluno informado");
            }
            return Ok(resultado);
        }
        [HttpGet("api/matricula/obter-por-curso/{idCurso}")]
        public IActionResult ObterPorCurso(int idCurso)
        {
            var resultado = _matriculaService.ObterPorCurso(idCurso);
            if (resultado is null || !resultado.Any())
            {
                return NotFound("Nenhuma matrícula encontrada para o curso informado");
            }
            return Ok(resultado);
        }
        [HttpGet("api/matricula/obter-ativos")]
        public IActionResult ObterAtivos()
        {
            var resultado = _matriculaService.ObterAtivos();
            if (resultado is null || !resultado.Any())
            {
                return NotFound("Nenhuma matrícula ativa encontrada");
            }
            return Ok(resultado);
        }
    }
}