using CoffeeShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        protected IActionResult HandleResult<T>(T result, string? message = null)
        {
            if (result == null)
                return NotFound(ApiResponse<T>.Fail(404, "Not Found"));

            return Ok(ApiResponse<T>.Ok(result, message));
        }

        protected IActionResult HandleCreated<T>(T result, string? message = null)
        {
            return StatusCode(201, ApiResponse<T>.Created(result, message));
        }
        protected IActionResult HandleSuccess(string? message = null)
        {
            return Ok(ApiResponse<string>.Ok(null!, message ?? "Success"));
        }

    }
}
