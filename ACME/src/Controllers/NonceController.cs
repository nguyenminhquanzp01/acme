using ACME.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ACME.Controllers;

[ApiController]
[AddNextNonce]

public class NonceController : ControllerBase
{
    [Route("/new-nonce", Name = "NewNonce")]
    [HttpGet, HttpHead]
    public ActionResult GetNewNonce()
    {
        if (HttpMethods.IsGet(HttpContext.Request.Method))
            return NoContent();
        else
            return Ok();
    }
}