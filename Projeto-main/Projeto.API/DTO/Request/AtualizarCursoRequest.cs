namespace Projeto.API.DTO.Request
{
    public class AtualizarCursoRequest
    {
        public int IdCurso { get; set; }
        public string Nome { get; set; }
        public string NomeCoordenador { get; set; }
        public bool Ativo { get; set; }
    }
}
