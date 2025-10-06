using Microsoft.AspNetCore.Mvc;

namespace Yarp.OrderApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var hostname = HttpContext.Request.Host.Value;

        return Ok($"Sipariş Alındı: {hostname}");
    }
}