namespace Pedidos.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public static NotFoundException Para(string recurso, object identificador)
    {
        return new NotFoundException($"{recurso} com identificador '{identificador}' não foi encontrado.");
    }
}
