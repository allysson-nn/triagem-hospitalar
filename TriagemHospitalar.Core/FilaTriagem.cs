namespace TriagemHospitalar.Core
{
    public class FilaTriagem
    {
        private readonly List<Paciente> _pacientes = [];
        public void AdicionarPaciente(Paciente paciente)
        {
            ArgumentNullException.ThrowIfNull(paciente);
            _pacientes.Add(paciente);
        }

        private static ClassificacaoRisco ClassificarRisco(Paciente paciente, DateTime horaAtual)
        {
            TimeSpan tempoEspera = horaAtual - paciente.HoraChegada;
            int nivelRisco = (int)paciente.ClassificacaoRisco; // Obtém o nível de risco do paciente (1 a 5), o (int) é para conversão do enum para int

            if(tempoEspera >= TimeSpan.FromMinutes(60) && nivelRisco > (int)ClassificacaoRisco.Emergencia)
            {
                // Se o paciente está esperando há mais de 60 minutos e não é emergência, aumenta a prioridade
                nivelRisco--;
            }

            return (ClassificacaoRisco)nivelRisco; // Retorna o nível de risco atualizado como enum
        }

        public IReadOnlyList<Paciente> ListarAguardando(DateTime horaAtual)
        {
            return _pacientes
                .OrderBy(p => ClassificarRisco(p, horaAtual))
                .ThenBy(p => p.HoraChegada)
                .ToList();
        }

        public Paciente? ChamarProximoPaciente(DateTime horaAtual)
        {
            var proximoPaciente = _pacientes
                .OrderBy(p => ClassificarRisco(p, horaAtual)) // Ordena pela classificação de risco
                .ThenBy(p => p.HoraChegada) // Em caso de empate, ordena pela hora de chegada
                .FirstOrDefault(); // Obtém o primeiro paciente da fila 

            if(proximoPaciente != null)
            {
                _pacientes.Remove(proximoPaciente); // Se proximoPaciente existir, remove ele da lista para não ser chamado novamente!
            }

            return proximoPaciente;
        }

    }
}
