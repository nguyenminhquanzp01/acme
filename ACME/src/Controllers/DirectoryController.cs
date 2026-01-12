using ACME.HttpModel;
using Microsoft.AspNetCore.Mvc;

public class DirectoryController : ControllerBase
{
  // private readonly IOptions<ACMEServerOptions> _options;

  // public DirectoryController(IOptions<ACMEServerOptions> options)
  // {
  //     _options = options;
  // }

  [Route("/", Name = "Directory")]
  [HttpGet]
  public ActionResult<DirectoryHttp> GetDirectory()
  {
    // var options = _options.Value;

    return new DirectoryHttp
    {
      NewNonce = Url.RouteUrl("NewNonce", null, "https"),
      NewAccount = Url.RouteUrl("NewAccount", null, "https"),
      NewOrder = Url.RouteUrl("NewOrder", null, "https"),
      NewAuthz = null,
      RevokeCert = null,    
      KeyChange = Url.RouteUrl("KeyChange", null, "https"),

      Meta = new DirectoryMetadata
      {
        ExternalAccountRequired = false,
        CAAIdentities = null,
        TermsOfService =  null,
        Website = null
      }
    };
  }
}