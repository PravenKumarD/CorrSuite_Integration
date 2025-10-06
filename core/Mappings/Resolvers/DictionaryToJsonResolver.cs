using AutoMapper;
using Newtonsoft.Json;

namespace corr.integration.common.mapping;

public class DictionaryToJsonResolver<TSource, TDestination> : IValueResolver<TSource, TDestination, string>
{
    private readonly string propertyName;

    public DictionaryToJsonResolver(string propertyName)
    {
        this.propertyName = propertyName;
    }

    public string Resolve(TSource source, TDestination destination, string destMember, ResolutionContext context)
    {
        var property = GetProperty(source, propertyName);
        if (property != null)
        {
            return JsonConvert.SerializeObject(property);
        }

        throw new ArgumentException($"Property '{propertyName}' not found on type '{typeof(TSource).Name}'");
    }

    private IDictionary<string, string> GetProperty(object source, string propertyName)
    {
        var property = source.GetType().GetProperty(propertyName);
        if (property == null)
        {
            return null;
        }

        return property.GetValue(source) as IDictionary<string, string>;
    }
}
