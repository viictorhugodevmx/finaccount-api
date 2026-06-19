using FinAccountApi.Dtos;
using FinAccountApi.Models;
using FinAccountApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinAccountApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AccountService _accountService;
    private readonly MovementService _movementService;
    private readonly DashboardService _dashboardService;

    public DashboardController(
        AccountService accountService,
        MovementService movementService,
        DashboardService dashboardService
    )
    {
        _accountService = accountService;
        _movementService = movementService;
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public ActionResult<ApiResponse<DashboardResponseDto>> GetDashboard()
    {
        List<Account> accounts = _accountService.GetRawAccounts();
        List<AccountMovement> movements = _movementService.GetRawMovements();

        DashboardResponseDto dashboard =
            _dashboardService.BuildDashboard(accounts, movements);

        return Ok(ApiResponse<DashboardResponseDto>.Ok(
            dashboard,
            "Dashboard retrieved successfully."
        ));
    }
}
