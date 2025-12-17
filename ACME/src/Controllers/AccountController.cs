using ACME.Exceptions;
using ACME.Filters;
using ACME.HttpModel;
using ACME.HttpModel.Requests;
using ACME.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace ACME.Controllers;

[AddNextNonce]
public class AccountController(IAccountService accountService) : ControllerBase
{
    [Route("/new-account", Name = "NewAccount")]
    [HttpPost]
    public async Task<ActionResult<AccountHttp>> CreateOrGetAccount(AcmeHeader header, AcmePayload<CreateOrGetAccount> payload)
    {
        if(payload.Value.OnlyReturnExisting)
            return await FindAccountAsync(payload);

        return await CreateAccountAsync(header, payload);
    }

    private async Task<ActionResult<AccountHttp>> CreateAccountAsync(AcmeHeader header, AcmePayload<CreateOrGetAccount> payload)
    {
        if (payload == null)
            throw new MalformedRequestException("Payload was empty or could not be read.");

        var account = await accountService.CreateAccountAsync(
            header.Jwk!, //Post requests are validated, JWK exists.
            payload.Value.Contact,
            payload.Value.TermsOfServiceAgreed,
            HttpContext.RequestAborted);

        var ordersUrl = Url.RouteUrl("OrderList", new { accountId = account.AccountId }, "https");
        var accountResponse = new AccountHttp(account, ordersUrl);

        var accountUrl = Url.RouteUrl("Account", new { accountId = account.AccountId }, "https");
        return new CreatedResult(accountUrl, accountResponse);
    }

    private Task<ActionResult<AccountHttp>> FindAccountAsync(AcmePayload<CreateOrGetAccount> payload)
    {
        throw new NotImplementedException();
    }

    [Route("/account/{accountId}", Name = "Account")]
    [HttpPost, HttpPut]
    public Task<ActionResult<AccountHttp>> SetAccount(string accountId)
    {
        throw new NotImplementedException();
    }

    [Route("/account/{accountId}/orders", Name = "OrderList")]
    [HttpPost]
    public Task<ActionResult<OrdersList>> GetOrdersList(string accountId, AcmePayload<object> payload)
    {
        throw new NotImplementedException();
    }
}