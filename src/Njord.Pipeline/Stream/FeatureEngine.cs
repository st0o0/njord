using Njord.Core;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Messages.Results;
using Njord.Messages.Stream;

namespace Njord.Pipeline.Stream;

internal sealed class FeatureEngine
{
    private static readonly KeyValuePair<string, object?> _missingDataTag = new("reason", "missing_data");
    private static readonly Dictionary<Type, string> _handlerNames = [];

    private readonly IReadOnlyList<IFeatureRule> _enabled;
    private readonly IFeatureRule? _weatherRule;
    private readonly int _ringDepth;
    private readonly TimeProvider _time;
    private readonly Dictionary<string, RingBuffer<LocationForecast>> _rings = new(StringComparer.OrdinalIgnoreCase);

    public FeatureEngine(IEnumerable<IFeatureRule> allFeatures, TimeProvider time)
    {
        _enabled = [.. allFeatures.Where(f => f.Enabled)];
        _weatherRule = _enabled.FirstOrDefault(f => f.Descriptor.Output == OutputKind.Weather);
        _ringDepth = _enabled.Count == 0 ? 1 : _enabled.Max(f => f.Descriptor.PollDepth) + 1;
        _time = time;
    }

    public IReadOnlyList<PipelineEvent> Process(DomainDataReceived received)
    {
        var events = new List<PipelineEvent>(4) { received.ToPipelineEvent() };

        if (!_rings.TryGetValue(received.Location.Name, out var ring))
        {
            ring = new RingBuffer<LocationForecast>(_ringDepth);
            _rings[received.Location.Name] = ring;
        }

        if (received.ModelId is { } modelId)
        {
            if (received.Data is DomainForecast<ForecastPoint> modelWeather)
            {
                var latest = ring.Count > 0 ? ring[0] : new LocationForecast(received.Location);
                latest = received.Domain == DomainKind.Forecast
                    ? latest.WithForecastModel(modelId, modelWeather)
                    : latest.WithEnsembleModel(modelId, modelWeather);
                if (ring.Count > 0)
                {
                    ring.ReplaceNewest(latest);
                }
                else
                {
                    ring.Push(latest);
                }
            }

            if (_weatherRule is not null && received.Data is DomainForecast<ForecastPoint> modelForecast)
            {
                var modelLf = new LocationForecast(received.Location, modelForecast);
                var modelRing = new RingBuffer<LocationForecast>(1);
                modelRing.Push(modelLf);
                foreach (var result in _weatherRule.ExecuteAll(modelRing, _time.GetUtcNow()))
                {
                    if (result is WeatherResult wr)
                    {
                        events.Add(wr with { ModelId = modelId });
                    }
                }
            }

            return events;
        }

        var current =
            (ring.Count > 0 ? ring[0] : new LocationForecast(received.Location)).With(received.Domain, received.Data);
        current = current with
        {
            ForecastModels = ring.Count > 0 ? ring[0].ForecastModels : null,
            EnsembleModels = ring.Count > 0 ? ring[0].EnsembleModels : null,
        };
        ring.Push(current);

        var now = _time.GetUtcNow();
        foreach (var feature in _enabled)
        {
            var requirements = feature.Descriptor.Requirements;
            var passive = !requirements.RequiresAnyDomain();
            if (!passive && !requirements.Requires(received.Domain))
            {
                continue;
            }

            if (!passive && !current.HasFields(requirements))
            {
                var type = feature.GetType();
                if (!_handlerNames.TryGetValue(type, out var handlerName))
                {
                    handlerName = type.Name;
                    _handlerNames[type] = handlerName;
                }

                Telemetry.HandlerSkipped.Add(1,
                    new KeyValuePair<string, object?>("handler", handlerName),
                    _missingDataTag);
                continue;
            }

            var results = feature.ExecuteAll(ring, now);
            if (results.Count > 0)
            {
                events.AddRange(results);
            }
        }

        return events;
    }
}
