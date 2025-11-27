using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Application.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _cursoRepository;

        public CursoService(ICursoRepository cursoRepository)
        {
            _cursoRepository = cursoRepository ?? throw new ArgumentNullException(nameof(cursoRepository));
        }

        public void Adicionar(Curso curso)
        {
            _cursoRepository.Adicionar(curso);
        }

        public List<Curso> ObterAtivos()
        {
            return _cursoRepository.ObterAtivos();
        }

        public void Atualizar(Curso curso)
        {
            _cursoRepository.Atualizar(curso);
        }

        public void Deletar(int IdCurso)
        {
            _cursoRepository.Deletar(IdCurso);
        }

        public Curso ObterCoordenador(string NomeCoordenador)
        {
            return _cursoRepository.ObterCoordenador(NomeCoordenador);
        }

        public Curso ObterPorId(int IdCurso)
        {
            return _cursoRepository.ObterPorId(IdCurso);
        }

        public List<Curso> ObterPorNome(string Nome)
        {
            return _cursoRepository.ObterPorNome(Nome);
        }

        public List<Curso> ObterTodos()
        {
            return _cursoRepository.ObterTodos();
        }
    }
}
