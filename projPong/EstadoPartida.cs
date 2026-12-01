namespace projPong
{
    /// <summary>
    /// Fases pelas quais uma partida passa.
    /// A thread do jogo só processa quadros quando o estado é EmAndamento;
    /// nos demais estados ela fica bloqueada (sem gastar CPU).
    /// </summary>
    public enum EstadoPartida
    {
        Aguardando,   
        EmAndamento,   
        Pausada,     
        Finalizada     
    }
}
