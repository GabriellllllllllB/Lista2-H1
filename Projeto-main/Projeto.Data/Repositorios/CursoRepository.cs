using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Data.Repositorios
{
    public class CursoRepository : ICursoRepository
    {
        public void Adicionar(Curso curso)
        {
            throw new NotImplementedException();
        }

        public List<Curso> ObterAtivos()
        {
            //select * from Curso where Ativo = 1

            throw new NotImplementedException();
        }

        public void Atualizar(Curso curso)
        {
            throw new NotImplementedException();
        }

        public void Deletar(int IdCurso)
        {
            throw new NotImplementedException();
        }

        public Curso ObterCoordenador(string NomeCoordenador)
        {
            //select * from Curso where NomeCoordenador = {NomeCoordenador}
            throw new NotImplementedException();
        }


        public Curso ObterPorId(int IdCurso)
        {]//select * from Curso where IdCurso = {IdCurso}
            throw new NotImplementedException();
        }

        public List<Curso> ObterPorNome(string Nome)
        {
            throw new NotImplementedException();
        }

        public List<Curso> ObterTodos()
        {]
            //select * from Curso
            throw new NotImplementedException();
        }
    }
}
