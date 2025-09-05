using Microsoft.AspNetCore.Routing;

namespace DependecyInjection.AssemblyFundamentals.MyEndpoints;

public interface IEndpoint
{
  void MapEndpoints(IEndpointRouteBuilder builder);
}
