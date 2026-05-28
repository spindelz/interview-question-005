using Domain.Models.SQL;
using Domain.Repositories.Sql;

namespace Domain.Services.V1_0;

public interface IQueueService
{
    Task<QueueTicket> GetNextTicketAsync();
    Task<QueueTicket?> GetCurrentTicketAsync();
    Task ResetQueueAsync();
}

public class QueueService : IQueueService
{
    private const int TotalQueueSlots = 260;
    private static readonly SemaphoreSlim QueueLock = new(1, 1);
    private readonly IQueueRepository _queueRepo;

    public QueueService(IQueueRepository queueRepo)
    {
        _queueRepo = queueRepo;
    }

    public async Task<QueueTicket> GetNextTicketAsync()
    {
        await QueueLock.WaitAsync();
        try
        {
            var currentTicket = await _queueRepo.GetCurrentTicketAsync();
            var nextTicketIndex = currentTicket is null
                ? 0
                : (currentTicket.CurrentIndex + 1) % TotalQueueSlots;

            var nextQueueNumber = BuildQueueNumber(nextTicketIndex);

            var ticketToCreate = new QueueTicket
            {
                CurrentIndex = nextTicketIndex,
                QueueNumber = nextQueueNumber,
                CreatedAt = DateTime.Now
            };

            await _queueRepo.CreateTicketAsync(ticketToCreate);

            return ticketToCreate;
        }
        finally
        {
            QueueLock.Release();
        }
    }

    public async Task<QueueTicket?> GetCurrentTicketAsync()
    {
        return await _queueRepo.GetCurrentTicketAsync();
    }

    public async Task ResetQueueAsync()
    {
        await QueueLock.WaitAsync();
        try
        {
            await _queueRepo.ResetQueueAsync();
        }
        finally
        {
            QueueLock.Release();
        }
    }

    private static string BuildQueueNumber(int ticketIndex)
    {
        var letterIndex = ticketIndex / 10;
        var digit = ticketIndex % 10;
        var prefix = (char)('A' + letterIndex);
        return $"{prefix}{digit}";
    }
}
