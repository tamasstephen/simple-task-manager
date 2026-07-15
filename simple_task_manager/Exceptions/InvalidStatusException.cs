namespace TicketManager.Exceptions;

public class InvalidStatusException : Exception
{

    public InvalidStatusException() {}

    public InvalidStatusException(string message) : base(message){}

}