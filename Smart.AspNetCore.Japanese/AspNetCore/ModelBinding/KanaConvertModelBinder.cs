namespace Smart.AspNetCore.ModelBinding;

using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Smart.Text.Japanese;

public sealed class KanaConvertModelBinder : IModelBinder
{
    private readonly KanaOption option;

    public KanaConvertModelBinder(KanaOption option)
    {
        this.option = option;
    }

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueProviderResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        var value = valueProviderResult.FirstValue;
        if (value is null)
        {
            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);
            bindingContext.Result = ModelBindingResult.Success(null);
            return Task.CompletedTask;
        }

        var converted = KanaConverter.Convert(value, option);
        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, new ValueProviderResult(converted, valueProviderResult.Culture));
        bindingContext.Result = ModelBindingResult.Success(bindingContext.ModelMetadata.ConvertEmptyStringToNull && String.IsNullOrWhiteSpace(converted) ? null : converted);
        return Task.CompletedTask;
    }
}

public sealed class KanaConvertModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        if (context.Metadata.ModelType != typeof(string))
        {
            return null;
        }

        var attribute = context.Metadata is DefaultModelMetadata meta
            ? meta.Attributes.Attributes.OfType<KanaConvertAttribute>().FirstOrDefault()
            : null;

        if (attribute is null)
        {
            return null;
        }

        var source = context.BindingInfo.BindingSource;
        if ((source is null) || !source.IsGreedy)
        {
            return new KanaConvertModelBinder(attribute.Option);
        }

        return source.CanAcceptDataFrom(BindingSource.Header)
            ? new HeaderModelBinder(context.Services.GetRequiredService<ILoggerFactory>(), new KanaConvertModelBinder(attribute.Option))
            : null;
    }
}
