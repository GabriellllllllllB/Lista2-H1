using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Entidades
{
    public class Curso
    {
        public Curso(int IdCurso, string Nome, string NomeCoordenador, bool Ativo)
        {
            this.IdCurso = IdCurso;
            this.Nome = Nome;
            this.NomeCoordenador = NomeCoordenador;
            this.Ativo = Ativo;
        }
        public int IdCurso { get; set; }
        public string Nome { get; set; }
        public string NomeCoordenador { get; set; }
        public bool Ativo { get; set; }

    }
}
