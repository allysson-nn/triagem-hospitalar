namespace TriagemHospitalar.Core
{
    public enum ClassificacaoRisco
    {
        Emergencia = 1,     // Vermelho - atendimento imediato
        MuitoUrgente = 2,   // Laranja 
        Urgente = 3,        // Amarelo 
        PoucoUrgente = 4,   // Verde 
        NaoUrgente = 5      // Azul
    }
}
