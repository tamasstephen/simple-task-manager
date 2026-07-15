namespace TicketManager.Services;

interface ITicketService
{
    public Ticket CreateTicket(Ticket ticket);
    
    public List<Ticket> GetTickets();

    public Ticket UpdateTicket(int id, Ticket ticket);

    public bool DeleteTicket(int id);
}