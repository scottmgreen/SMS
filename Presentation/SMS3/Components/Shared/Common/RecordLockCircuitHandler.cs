using Microsoft.AspNetCore.Components.Server.Circuits;
using SMS_Application.Interfaces;

namespace SMS3.Components.Shared;

public sealed class RecordLockCircuitHandler : CircuitHandler
{
    private readonly IReportGraphLockService _reportGraphLockService;
    private readonly ICurrentUserService _currentUserService;

    public RecordLockCircuitHandler(
        IReportGraphLockService reportGraphLockService,
        ICurrentUserService currentUserService)
    {
        _reportGraphLockService = reportGraphLockService;
        _currentUserService = currentUserService;
    }

    public override async Task OnCircuitClosedAsync(
        Circuit circuit,
        CancellationToken cancellationToken)
    {
        await _reportGraphLockService.ReleaseOwnedAsync(
            _currentUserService.UserCode,
            nameof(RecordLockCircuitHandler),
            "RecordGraph",
            "CircuitClosed");
    }
}
