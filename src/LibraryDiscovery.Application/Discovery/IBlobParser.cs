using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Discovery;

public interface IBlobParser
{
    SearchQuery Parse(string blob);
}