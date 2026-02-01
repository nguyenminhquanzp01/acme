using ACME.Exceptions;
using ACME.HttpModel.Requests;
using ACME.Model;
using ACME.Services.Abstract;
using Microsoft.IdentityModel.Tokens;

namespace ACME.Services;


public class DefaultRequestValidationService(
    IAccountService accountService,
    INonceService nonceService,
    ILogger<DefaultRequestValidationService> logger)
    : IRequestValidationService
{
    private readonly IAccountService _accountService = accountService;
    private readonly INonceService _nonceService = nonceService;

    private readonly string[] _supportedAlgs = new[] { "RS256" };

    public async Task ValidateRequestAsync(AcmeRawPostRequest request, AcmeHeader header,
        string requestUrl, CancellationToken cancellationToken)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));
        if (header is null)
            throw new ArgumentNullException(nameof(header));
        if (string.IsNullOrWhiteSpace(requestUrl))
            throw new ArgumentNullException(nameof(requestUrl));

        ValidateRequestHeader(header, requestUrl);
        await ValidateNonceAsync(header.Nonce, cancellationToken);
        await ValidateSignatureAsync(request, header, cancellationToken);
    }

    private void ValidateRequestHeader(AcmeHeader header, string requestUrl)
    {
        if (header is null)
            throw new ArgumentNullException(nameof(header));

        logger.LogDebug("Attempting to validate AcmeHeader ...");

        if (!Uri.IsWellFormedUriString(header.Url, UriKind.RelativeOrAbsolute))
            throw new MalformedRequestException("Header Url is not well-formed.");

        if (header.Url != requestUrl)
            throw new NotAuthorizedException();

        if (!_supportedAlgs.Contains(header.Alg))
            throw new BadSignatureAlgorithmException();

        if (header is { Jwk: not null, Kid: not null })
            throw new MalformedRequestException("Do not provide both Jwk and Kid.");
        if (header.Jwk == null && header.Kid == null)
            throw new MalformedRequestException("Provide either Jwk or Kid.");

        logger.LogDebug("successfully validated AcmeHeader.");
    }

    private async Task ValidateNonceAsync(string? nonce, CancellationToken cancellationToken)
    {
        logger.LogDebug("Attempting to validate replay nonce ...");
        if (string.IsNullOrWhiteSpace(nonce))
        {
            logger.LogDebug($"Nonce was empty.");
            throw new BadNonceException();
        }

        if (!await _nonceService.TryRemoveNonceAsync(new Nonce(nonce), cancellationToken))
        {
            logger.LogDebug($"Nonce was invalid.");
            throw new BadNonceException();
        }

        logger.LogDebug("successfully validated replay nonce.");
    }

    private async Task ValidateSignatureAsync(AcmeRawPostRequest request, AcmeHeader header, CancellationToken cancellationToken)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));
        if (header is null)
            throw new ArgumentNullException(nameof(header));

        logger.LogDebug("Attempting to validate signature ...");

        var jwk = header.Jwk;
        if (jwk == null)
        {
            try
            {
                var accountId = header.GetAccountId();
                Console.WriteLine("accountId: " + accountId);
                var account = await _accountService.LoadAccountAsync(accountId, cancellationToken);
                Console.WriteLine("account: " + account.AccountId);
                jwk = account?.Jwk;
            }
            catch (InvalidOperationException)
            {
                throw new MalformedRequestException("KID could not be found.");
            }
        }

        if (jwk == null)
            throw new MalformedRequestException("Could not load JWK.");

        var securityKey = jwk.SecurityKey;

        using var signatureProvider = new AsymmetricSignatureProvider(securityKey, header.Alg);
        var plainText = System.Text.Encoding.UTF8.GetBytes($"{request.Header}.{request.Payload ?? ""}");
        var signature = Base64UrlEncoder.DecodeBytes(request.Signature);

        if (!signatureProvider.Verify(plainText, signature))
            throw new MalformedRequestException("The signature could not be verified");

        logger.LogDebug("successfully validated signature.");
    }
}
