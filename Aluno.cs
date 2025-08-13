using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tcc_01
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public int? TurmaId { get; set; }
        public string TipoUsuario { get; set; } = "aluno";



    }
    public static class Sessao
    {
        public static Aluno AlunoLogado { get; set; }


    }
}
