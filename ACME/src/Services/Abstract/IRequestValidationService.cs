using ACME.HttpModel.Requests;

namespace ACME.Services.Abstract;

public interface IRequestValidationService
{
    Task ValidateRequestAsync(AcmeRawPostRequest request, AcmeHeader header,
        string requestUrl, CancellationToken cancellationToken);
}