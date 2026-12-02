using Njord.Core.Configuration;

namespace Njord.Grpc.Configuration;

public sealed class GrpcOptions : IConfigSection
{
    private const string SectionName = "Njord:Grpc";
    static string IConfigSection.SectionName => SectionName;

    /// <summary>
    /// Interval after which an idle entity stream gets a keep-alive event. It must stay well below the
    /// subscriber-side idle timeout (<see cref="NjordGrpcService.StreamIdleTimeout"/>).
    /// </summary>
    public TimeSpan KeepAliveInterval { get; set; } = TimeSpan.FromSeconds(30);
}
