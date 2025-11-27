using Projeto.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Interfaces
{
    public interface IMatriculaRepository
    {
        public void Adicionar(Matricula matricula);
        public void Atualizar(Matricula matricula);
        void Deletar(Matricula matricula);
        public List<Matricula> ObterTodos();
        public List<Matricula> ObterPorId(string IdMatricula);
        public List<Matricula> ObterPorAluno(int IdAluno);
        public List<Matricula> ObterPorCurso(int IdCurso);
        public List<Matricula> ObterAtivos();

        public Matricula ObterPorAlunoPorCurso(int IdAluno, int IdCurso);

    }
}
