using Domain.Datas;
using Domain.Models.SQL;
using Microsoft.EntityFrameworkCore;

namespace Domain.Repositories.Sql;
public interface IQueueRepository
{
    Task<QueueTicket?> GetCurrentTicketAsync();
    Task ResetQueueAsync();
    Task<QueueTicket> CreateTicketAsync(QueueTicket queueTicket);
}
public class QueueRepository : IQueueRepository
{
    private readonly AppDbContext _context;

    public QueueRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<QueueTicket> CreateTicketAsync(QueueTicket queueTicket)
    {
        _context.QueueTickets.Add(queueTicket);
        await _context.SaveChangesAsync();
        return queueTicket;
    }

    public async Task<QueueTicket?> GetCurrentTicketAsync()
    {
        return await _context.QueueTickets
            .OrderByDescending(ticket => ticket.Id)
            .FirstOrDefaultAsync();
    }

    public async Task ResetQueueAsync()
    {
        var allTickets = await _context.QueueTickets.ToListAsync();
        _context.QueueTickets.RemoveRange(allTickets);
        await _context.SaveChangesAsync();
    }
}
