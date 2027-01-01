using Microsoft.AspNetCore.Mvc;
using TradeManager.API.Errors;
using TradeManager.Application.Models.Common;

namespace TradeManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected IActionResult Respond<T>(Result<T> result)
        {
            if (result.Error is not null)
                return StatusCode(result.StatusCode,
                    new ApiResponse(result.StatusCode, result.Error));

            return result.StatusCode == 204
                ? NoContent()
                : StatusCode(result.StatusCode, result.Value);
        }
    }
}
