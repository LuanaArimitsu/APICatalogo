namespace APICatalogo.Logging
{
    public class CustomLoggerProviderConfiguration
    {
        public LogLevel LogLevel { get; set; } = LogLevel.Warning; //Define o nível mínimo de log a ser registrado, com o padrão LogLevel.Warning
        public int EventId { get; set; } = 0; // Define o ID do evento para os logs, com o padrão sendo 0
    }
}
