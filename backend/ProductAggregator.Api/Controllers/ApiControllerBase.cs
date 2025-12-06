using Microsoft.AspNetCore.Mvc;

namespace ProductAggregator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
}