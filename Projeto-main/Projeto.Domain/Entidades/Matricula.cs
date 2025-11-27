using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Entidades
{
    public class Matricula
    {
        public Matricula(int IdAluno, int IdCurso, int DataMatricula, bool Ativo)
        {
            this.IdAluno = IdAluno;
            this.IdCurso = IdCurso;
            this.DataMatricula = DataMatricula;
            this.Ativo = Ativo;
        }
        public int IdMatricula { get; set; }
        public int IdAluno { get; set; }
        public int IdCurso { get; set; }
        public int DataMatricula { get; set; }
        public bool Ativo { get; set; }
    }
}
