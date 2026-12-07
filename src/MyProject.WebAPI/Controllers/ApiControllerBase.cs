using Microsoft.AspNetCore.Mvc;

namespace MyProject.WebAPI.Controllers;

/// <summary>
/// Base for all API controllers: versioned route, JSON in/out.
/// Controllers stay thin — they translate HTTP to MediatR requests and nothing else.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase;
