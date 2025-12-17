using ACME.HttpModel.Requests;
using ACME.Services.Abstract;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ACME.ModelBinding;

public class AcmePayloadBinder<TPayload>
    (IAcmeRequestProvider requestProvider) : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        if (bindingContext is null)
            throw new ArgumentNullException(nameof(bindingContext));

        var acmePayload = new AcmePayload<TPayload>(requestProvider.GetPayload<TPayload>());
        bindingContext.Result = ModelBindingResult.Success(acmePayload);

        return Task.CompletedTask;
    }
}