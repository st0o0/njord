using System.Collections.Immutable;
using Njord.Core.AirQuality;
using Njord.Core.Flood;
using Njord.Core.Forecast;
using Njord.Core.Marine;
using Njord.Core.Seasonal;

namespace Njord.Core.Domain;

public readonly record struct ForecastInput(DomainForecast<ForecastPoint> Forecast);
public readonly record struct ForecastEnsembleInput(DomainForecast<ForecastPoint> Forecast, DomainForecast<EnsemblePoint>? Ensemble = null);
public readonly record struct AqInput(DomainForecast<AirQualityPoint> AirQuality);
public readonly record struct ForecastAqInput(DomainForecast<ForecastPoint> Forecast, DomainForecast<AirQualityPoint> AirQuality);
public readonly record struct FloodInput(DomainForecast<FloodPoint> Flood);
public readonly record struct FloodForecastInput(DomainForecast<FloodPoint> Flood, DomainForecast<ForecastPoint> Forecast);
public readonly record struct MarineInput(DomainForecast<MarinePoint> Marine);
public readonly record struct MarineForecastInput(DomainForecast<MarinePoint> Marine, DomainForecast<ForecastPoint> Forecast);
public readonly record struct EnsembleInput(DomainForecast<EnsemblePoint> Ensemble);
public readonly record struct SeasonalInput(DomainForecast<SeasonalPoint> Seasonal);
public readonly record struct MarineForecastEnsembleInput(DomainForecast<MarinePoint> Marine, DomainForecast<ForecastPoint> Forecast, DomainForecast<EnsemblePoint>? Ensemble = null);
public readonly record struct ForecastAqEnsembleInput(DomainForecast<ForecastPoint> Forecast, DomainForecast<AirQualityPoint> AirQuality, DomainForecast<EnsemblePoint>? Ensemble = null);
public readonly record struct ForecastAqMarineEnsembleInput(DomainForecast<ForecastPoint> Forecast, DomainForecast<AirQualityPoint> AirQuality, DomainForecast<MarinePoint>? Marine = null, DomainForecast<EnsemblePoint>? Ensemble = null);
public readonly record struct ForecastModelsInput(ImmutableDictionary<string, DomainForecast<ForecastPoint>> Models);
public readonly record struct EnsembleModelsInput(ImmutableDictionary<string, DomainForecast<ForecastPoint>> Models);
