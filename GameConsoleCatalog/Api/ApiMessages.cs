namespace GameConsoleCatalog.Api
{
    // типы, описывающие сообщения API

    // StringMessage - объект с текстовым сообщением
    public record StringMessage(string Message);

    // ErrorMessage - объект для описания ошибки API
    public record ErrorMessage(string Type, string Message);
}
