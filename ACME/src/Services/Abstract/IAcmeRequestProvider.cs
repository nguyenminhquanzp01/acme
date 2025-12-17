using ACME.HttpModel.Requests;

namespace ACME.Services.Abstract;
public interface IAcmeRequestProvider
{
    void Initialize(AcmeRawPostRequest rawPostRequest);
    /// <summary>
    /// Returns the initialized ACME raw post request.
    /// </summary>
    /// <returns></returns>
    AcmeRawPostRequest GetRequest();

    /// <summary>
    /// Get 
    /// </summary>
    /// <returns></returns>
    AcmeHeader GetHeader();
    
    TPayload GetPayload<TPayload>();
}
