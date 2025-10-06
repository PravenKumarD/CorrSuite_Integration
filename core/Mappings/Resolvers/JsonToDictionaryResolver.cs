using AutoMapper;
using Newtonsoft.Json;

namespace corr.integration.common.mapping;

public class JsonToDictionaryResolver<TSource, TDestination> : IValueResolver<TSource, TDestination, Dictionary<string, string>>
{
    private readonly string _jsonPropertyName;

    public JsonToDictionaryResolver(string jsonPropertyName)
    {
        _jsonPropertyName = jsonPropertyName;
    }

    public Dictionary<string, string> Resolve(TSource source, TDestination destination, Dictionary<string, string> destMember, ResolutionContext context)
    {
        var jsonProperty = source.GetType().GetProperty(_jsonPropertyName);
        if (jsonProperty == null)
        {
            throw new ArgumentException($"Property '{_jsonPropertyName}' not found on type '{source.GetType().Name}'");
        }

        var jsonValue = jsonProperty.GetValue(source) as string;
        if (jsonValue == null)
        {
            return new Dictionary<string, string>();
        }

        return JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonValue);
    }
}
