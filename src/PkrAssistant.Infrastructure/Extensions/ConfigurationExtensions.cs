using Microsoft.Extensions.Configuration;

namespace PkrAssistant.Infrastructure.Extensions;

public static class ConfigurationExtensions
{
    public static TSection GetSectionAs<TSection>(this IConfiguration configuration, string key)
        where TSection : class, new()
    {
        var section = configuration
            .GetSection(key)  // Всегда возвращает IConfigurationSection, не null
            .Get<TSection>(); // Возвращает default(TSection), то есть null, при неудачной попытке привязать секцию

        return section ?? new TSection();
    }
}
