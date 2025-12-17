using ACME.Services.Abstract;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ACME.ModelBinding;

public class AcmeHeaderBinder(IAcmeRequestProvider requestProvider) : IModelBinder
{
    private readonly IAcmeRequestProvider _requestProvider = requestProvider;

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        if (bindingContext is null)
            throw new ArgumentNullException(nameof(bindingContext));

        var acmeHeader = _requestProvider.GetHeader();
        bindingContext.Result = ModelBindingResult.Success(acmeHeader);

        return Task.CompletedTask;
    }
}