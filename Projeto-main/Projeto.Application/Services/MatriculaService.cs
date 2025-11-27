using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Application.Services
{
    internal class MatriculaService : IMatriculaService
    {
        private readonly IMatriculaRepository _matriculaRepository;

        public MatriculaService(IMatriculaRepository matriculaRepository)
        {
            _matriculaRepository = matriculaRepository;
        }

        public void Adicionar(Matricula matricula)
        {
            var resultadoMatricula = _matriculaRepository.ObterPorAlunoPorCurso(matricula.IdAluno, matricula.IdCurso);

            if (resultadoMatricula != null)
            {
                throw new Exception("Aluno já possui matricula no curso informado");
            }

            _matriculaRepository.Adicionar(matricula);
        }

        public List<Matricula> ObterAtivos()
        {
            return _matriculaRepository.ObterAtivos();
        }

        public List<Matricula> ObterPorId(string IdMatricula)
        {
            return _matriculaRepository.ObterPorId(IdMatricula);
        }
        public void Atualizar(Matricula matricula)
        {

            _matriculaRepository.Atualizar(matricula);
        }

        public void Deletar(Matricula matricula)
        {

            _matriculaRepository.Deletar(matricula);
        }

        public List<Matricula> ObterPorAluno(int IdAluno)
        {
            return _matriculaRepository.ObterPorAluno(IdAluno);
        }

        public List<Matricula> ObterPorCurso(int IdCurso)
        {
            return _matriculaRepository.ObterPorCurso(IdCurso);
        }

        public List<Matricula> ObterTodos()
        {
            return _matriculaRepository.ObterTodos();
        }
    }
}
