using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Data.Repositorios
{
    internal class MatriculaRepository : IMatriculaRepository
    {
        public void Adicionar(Matricula matricula)
        {
            throw new NotImplementedException();
        }

        public List<Matricula> ObterAtivos()
        {
            throw new NotImplementedException();
        }
        public List<Matricula> ObterPorId(string IdMatricula)
        {            
            throw new NotImplementedException();
        }
        public void Atualizar(Matricula matricula)
        {
            throw new NotImplementedException();
        }

        public void Deletar(Matricula matricula)
        {
            throw new NotImplementedException();
        }

        public List<Matricula> ObterPorAluno(int IdAluno)
        {
            throw new NotImplementedException();
        }

        public List<Matricula> ObterPorCurso(int IdCurso)
        {
            throw new NotImplementedException();
        }

        public List<Matricula> ObterPorNome(string Nome)
        {
            throw new NotImplementedException();
        }

        public List<Matricula> ObterTodos()
        {
            throw new NotImplementedException();
        }

        public Matricula ObterPorAlunoPorCurso(int IdAluno, int IdCurso)
        {
            throw new NotImplementedException();
        }
    }
}
