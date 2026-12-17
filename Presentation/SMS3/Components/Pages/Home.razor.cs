using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using SMS3.Components.Shared;
namespace SMS3.Components.Pages;

public partial class Home
{
    [Inject] private IReportGraphLockService _reportGraphLockService { get; set; } = default!;

    private bool IsAuthenticated => _currentUserService.IsAuthenticated;
    private string? CurrentUserName => _currentUserService.UserDisplayName;
    private string? CurrentUserType => _currentUserService.UserType;

    protected override async Task OnInitializedAsync()
    {
        if (_currentUserService.IsAuthenticated)
        {
            await _reportGraphLockService.ReleaseOwnedAsync(
                _currentUserService.UserCode,
                nameof(Home),
                "RecordGraph",
                "HomeEntered");
        }
    }
}


