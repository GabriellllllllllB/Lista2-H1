using Microsoft.AspNetCore.Mvc;
using Projeto.API.DTO.Request;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;

namespace Projeto.API.Controllers
{
    public class CursoController : ControllerBase
    {
        private readonly ICursoService _cursoService;

        public CursoController(ICursoService cursoService)
        {
            _cursoService = cursoService;
        }


        [HttpPost("api/curso/adicionar")]
        public IActionResult Adicionar(NovoCursoRequest novoCursoRequest)
        {
            return Ok();
        }


        [HttpPut("api/curso/atualizar")]
        public IActionResult Atualizar(AtualizarCursoRequest atualizarCursoRequest)
        {
            return Ok();
        }

        [HttpDelete("api/curso/remover/{idCurso}")]
        public IActionResult Remover(int idCurso)
        {
            var resultado = _cursoService.ObterPorId(idCurso);
            if(resultado is null)
            {
                return NotFound("Curso não encontrado");
            }
            _cursoService.Deletar(idCurso);
            return Ok();
        }

        [HttpGet("api/curso/obter-por-coordenador/{coordenador}")]
        public IActionResult ObterPorCoordenador(string coordenador)
        {
            var resultado = _cursoService.ObterCoordenador(coordenador);
            if(resultado is null)
            {
                return NotFound("Curso não encontrado");
            }
            return Ok(resultado);
        }

        [HttpGet("api/curso/obter-todos")]
        public IActionResult ObterTodos()
        {
            var resultado = _cursoService.ObterTodos();

            if (resultado is null || !resultado.Any())
            {
                return NotFound("Nenhum curso encontrado");
            }

            return Ok(resultado);

        }

        [HttpGet("api/curso/obter-por-id/{idCurso}")]
        public IActionResult ObterPorId(int idCurso)
        {
            var resultado = _cursoService.ObterPorId(idCurso);
            if(resultado is null)
            {
                return NotFound("Curso não encontrado");
            }

            return Ok(resultado);
        }

        [HttpGet("api/curso/obter-por-nome/{nome}")]
        public IActionResult ObterPorNome(string nome)
        {
            var resultado = _cursoService.ObterPorNome(nome);
            if(resultado is null || !resultado.Any())
            {
                return NotFound("Curso não encontrado");
            }
            return Ok(resultado);
        }

        [HttpGet("api/curso/obter-ativo")]
        public IActionResult ObterAtivo()
        {
            var resultado = _cursoService.ObterAtivos();
            if(resultado is null)
            {
                return NotFound("Curso não encontrado");
            }
            return Ok(resultado);
        }

    }


}
