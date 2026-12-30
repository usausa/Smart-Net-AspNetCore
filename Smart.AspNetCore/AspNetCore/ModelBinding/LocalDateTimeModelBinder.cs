namespace Smart.AspNetCore.ModelBinding;

using System;
using System.Globalization;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.ModelBinding;

public sealed class LocalDateTimeModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (value != ValueProviderResult.None)
        {
            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
            if (DateTime.TryParse(value.FirstValue, CultureInfo.InvariantCulture, out var date))
            {
                bindingContext.Result = ModelBindingResult.Success(DateTime.SpecifyKind(date, DateTimeKind.Local));
            }
            else if (!String.IsNullOrWhiteSpace(value.FirstValue))
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, new FormatException(), bindingContext.ModelMetadata);
            }
            else if (bindingContext.ModelMetadata.IsReferenceOrNullableType)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, bindingContext.ModelMetadata.ModelBindingMessageProvider.ValueMustNotBeNullAccessor(value.ToString()));
            }
        }

        return Task.CompletedTask;
    }
}

public sealed class LocalDateTimeModelBinderProvider : IModelBinderProvider
{
    private static readonly LocalDateTimeModelBinder Binder = new();

    public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
        (context.Metadata.ModelType == typeof(DateTime)) || (context.Metadata.ModelType == typeof(DateTime?))
            ? Binder
            : null;
}
