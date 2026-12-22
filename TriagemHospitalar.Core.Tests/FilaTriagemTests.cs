namespace TriagemHospitalar.Core.Tests
{
    public class FilaTriagemTests
    {
        [Fact]
        public void ChamarProximoPaciente_DevePriorizarEmergenciaSobrePoucoUrgente()
        {
            // Arrange

            var fila = new FilaTriagem();
            var horaBase = new DateTime(2026, 12, 16, 10, 0, 0); // Hora simulada para o teste: 10:00 AM

            var pacienteVerde = new Paciente("Paciente Verde", ClassificacaoRisco.NaoUrgente, horaBase, "V-01");
            var pacienteVermelho = new Paciente("Paciente Vermelho", ClassificacaoRisco.Emergencia, horaBase.AddMinutes(5), "E-01"); // Paciente vermelho chega 5 minutos depois do paciente verde

            fila.AdicionarPaciente(pacienteVerde);
            fila.AdicionarPaciente(pacienteVermelho);

            // Act

            var chamado = fila.ChamarProximoPaciente(horaBase.AddMinutes(10)); // Simula a chamada do próximo paciente às 10:10 AM

            // Assert (Verificação)

            Assert.NotNull(chamado);
            Assert.Equal("E-01", chamado.Senha);

        }

        [Fact]
        public void ChamarProximoPaciente_ComMesmoRisco_DeveChamarQuemChegouPrimeiro()
        {
            // Arrange
            var fila = new FilaTriagem();
            var horaBase = new DateTime(2026, 12, 16, 10, 0, 0); // Hora simulada para o teste: 10:00 AM

            var paciente1 = new Paciente("Paciente 1", ClassificacaoRisco.NaoUrgente, horaBase, "V-01");
            var paciente2 = new Paciente("Paciente 2", ClassificacaoRisco.NaoUrgente, horaBase.AddMinutes(5), "V-02");

            fila.AdicionarPaciente(paciente1);
            fila.AdicionarPaciente(paciente2);

            // Act
            var chamado = fila.ChamarProximoPaciente(horaBase.AddMinutes(10));

            // Assert
            Assert.NotNull(chamado);
            Assert.Equal("V-01", chamado.Senha);
        }

        [Fact]
        public void AdicionarPaciente_PacienteNull_DeveLancarArgumentNullException()
        {
            // Arrange
            var fila = new FilaTriagem();
            var horaBase = new DateTime(2026, 12, 16, 10, 0, 0); // Hora simulada para o teste: 10:00 AM
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => fila.AdicionarPaciente(null!)); //O ! no final é o null-forgiving operator. Ele é usado para informar ao compilador que você está ciente de que o valor pode ser nulo, mas deseja tratá-lo como não nulo.
        }

        [Fact]
        public void ChamarProximoPaciente_FilaVazia_DeveRetornarNull()
        {
            // Arrange
            var fila = new FilaTriagem();
            var horaBase = new DateTime(2026, 12, 16, 10, 0, 0); // Hora simulada para o teste: 10:00 AM;

            // Act
            var chamado = fila.ChamarProximoPaciente(horaBase);

            // Assert
            Assert.Null(chamado);
        }

        [Fact]
        public void ChamarProximoPaciente_DeveRemoverPacienteChamadoDaFila()
        {
            // Arrange
            var fila = new FilaTriagem();
            var horaBase = new DateTime(2026, 12, 16, 10, 0, 0); // Hora simulada para o teste: 10:00 AM;

            var paciente1 = new Paciente("Paciente 1", ClassificacaoRisco.NaoUrgente, horaBase, "V-01");
            var paciente2 = new Paciente("Paciente 2", ClassificacaoRisco.Urgente, horaBase.AddMinutes(5), "V-02");

            fila.AdicionarPaciente(paciente1);
            fila.AdicionarPaciente(paciente2);

            // Act
            var aguardandoAntesDoChamado = fila.ListarAguardando(horaBase.AddMinutes(10));

            var chamado = fila.ChamarProximoPaciente(horaBase.AddMinutes(20));

            var aguardandoAposChamado = fila.ListarAguardando(horaBase.AddMinutes(20));

            
            // Assert
            Assert.Contains(paciente2, aguardandoAntesDoChamado);

            Assert.NotNull(chamado);
            Assert.Equal("V-02", chamado.Senha); // Paciente 2 deve ser chamado primeiro devido à urgência

            Assert.DoesNotContain(paciente2, aguardandoAposChamado); // Verifica se o paciente 2 chamado foi removido da fila
            Assert.Contains(paciente1, aguardandoAposChamado); // Paciente 1 ainda deve estar na fila
        }

        [Theory]
        [InlineData(59, false)]
        [InlineData(60, true)]
        public void PacienteEspera60min_DevePromoverSeNaoChamado(int minutosDeEspera, bool devePromover)
        {
            // Arrange
            var fila = new FilaTriagem();
            var horaBase = new DateTime(2026, 12, 16, 10, 0, 0); // Hora simulada para o teste: 10:00 AM
            var horaChamada = horaBase.AddMinutes(minutosDeEspera);

            var pacienteAntigo = new Paciente("PacienteAntigo", ClassificacaoRisco.NaoUrgente, horaBase, "V-01");
            var pacienteNovo = new Paciente("PacienteNovo", ClassificacaoRisco.PoucoUrgente, horaBase.AddMinutes(20), "V-02");

            fila.AdicionarPaciente(pacienteAntigo);
            fila.AdicionarPaciente(pacienteNovo);

            // Act
            var chamado = fila.ChamarProximoPaciente(horaChamada);

            // Assert
            
            Assert.NotNull(chamado);

            if (devePromover)
            {
                Assert.Equal("V-01", chamado.Senha); // Paciente antigo deve ser chamado primeiro   
            }
            else
            {
                Assert.Equal("V-02", chamado.Senha); // Paciente novo deve ser chamado primeiro
            }
        }

        [Fact]
        public void ChamarProximoPaciente_EmergenciaComEsperaLonga_NaoDevePromover()
        {
            // Arrange
            var fila = new FilaTriagem();
            var horaBase = new DateTime(2026, 12, 16, 10, 0, 0); // Hora simulada para o teste: 10:00 AM

            var pacienteEmergenciaAntigo = new Paciente("PacienteEmergenciaAntigo", ClassificacaoRisco.Emergencia, horaBase, "E-01");
            var pacienteEmergenciaNovo = new Paciente("PacienteEmergenciaNovo", ClassificacaoRisco.Emergencia, horaBase.AddMinutes(10), "E-02");

            fila.AdicionarPaciente(pacienteEmergenciaAntigo);
            fila.AdicionarPaciente(pacienteEmergenciaNovo);

            var horaChamada = horaBase.AddHours(2);

            // Act
            var chamado = fila.ChamarProximoPaciente(horaChamada); // Chama o próximo paciente após 2 horas
            var aguardando = fila.ListarAguardando(horaChamada);

            // Assert
            Assert.NotNull(chamado);
            Assert.Equal(pacienteEmergenciaAntigo, chamado);
            Assert.Equal(ClassificacaoRisco.Emergencia, chamado.ClassificacaoRisco); // Verifica se o paciente chamado ainda é de emergência

            Assert.DoesNotContain(pacienteEmergenciaAntigo, aguardando); // Paciente chamado deve ser removido da fila
            var filaRestante = Assert.Single(aguardando); // Apenas um paciente deve permanecer na fila
            Assert.Equal(pacienteEmergenciaNovo, filaRestante); // O paciente restante deve ser o pacienteEmergenciaNovo
            Assert.Equal(ClassificacaoRisco.Emergencia, filaRestante.ClassificacaoRisco); // Verifica se o paciente restante ainda é de emergência

        }

    }
}
