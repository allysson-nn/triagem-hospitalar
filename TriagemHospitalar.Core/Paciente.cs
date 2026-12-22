namespace TriagemHospitalar.Core
{
    public class Paciente
    {
        public Paciente(string nome, ClassificacaoRisco classificacaoRisco, DateTime horaChegada, string senha)
        {
            Nome = nome;
            ClassificacaoRisco = classificacaoRisco;
            HoraChegada = horaChegada;
            Senha = senha;
        }

        public string Nome { get; }
        public ClassificacaoRisco ClassificacaoRisco { get; }
        public DateTime HoraChegada { get; }
        public string Senha { get; }

    }
}
