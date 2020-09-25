using Microsoft.Extensions.Configuration;

namespace GRC.Configuration
{
    public interface IAppConfigurationAccessor
    {
        IConfigurationRoot Configuration { get; }
    }
}
