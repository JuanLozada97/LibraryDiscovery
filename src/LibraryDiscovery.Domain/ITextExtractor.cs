using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Domain;

public interface ITextExtractor
{
    ExtractedQuery Extract(string rawBlob);
}
