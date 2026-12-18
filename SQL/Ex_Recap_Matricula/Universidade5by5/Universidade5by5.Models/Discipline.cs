namespace Universidade5by5.Models
{
    public class Discipline
    {

        public string SIGLA { get; set; }
        public string NOME { get; set; }
        public string EMENTA { get; set; }
        public int CARGA_HORARIA { get; set; }
        public string? Situation { get; set; }

        public Discipline(string sigla, string name, string syllabus, int workload, string? situation = null)
        {
            SIGLA = sigla;
            NOME = name;
            EMENTA = syllabus;
            CARGA_HORARIA = workload;
            Situation = situation;
        }

    }
}
