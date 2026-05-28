using Domain.Services.V1_0;
using Microsoft.AspNetCore.Mvc;
using Domain.Helpers.V1_0;
namespace Service.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;
    private static readonly object EmptyQueueState = new { QueueNumber = "00", CurrentIndex = -1 };

    public QueueController(IQueueService queueService)
    {
        _queueService = queueService;
    }

    [HttpPost("reset")]
    public async Task<ApiResponse> ResetQueueAsync()
    {
        await _queueService.ResetQueueAsync();
        return new ApiResponse(true, StatusCodes.Status200OK, "Queue reset successfully");
    }

    [HttpGet("next")]
    public async Task<ApiResponse> GetNextTicketAsync()
    {
        var createdTicket = await _queueService.GetNextTicketAsync();
        return new ApiResponse(true, StatusCodes.Status200OK, createdTicket);
    }
    
    [HttpGet("current")]
    public async Task<ApiResponse> GetCurrentTicketAsync()
    {
        var currentTicket = await _queueService.GetCurrentTicketAsync();
        return new ApiResponse(true, StatusCodes.Status200OK, currentTicket ?? EmptyQueueState);
    }
}
