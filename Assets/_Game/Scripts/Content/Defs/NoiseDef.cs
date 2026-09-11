using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace HoldYourGround.Content.Defs;

public class NoiseDef
{
    [JsonProperty("frequency")] public float Frequency { get; set; } = 0.015f;
    [JsonProperty("noiseType"), JsonConverter(typeof(StringEnumConverter))] public FastNoiseLite.NoiseType NoiseType { get; set; } = FastNoiseLite.NoiseType.OpenSimplex2;
    [JsonProperty("fractalType"), JsonConverter(typeof(StringEnumConverter))] public FastNoiseLite.FractalType FractalType { get; set; } = FastNoiseLite.FractalType.FBm;
    [JsonProperty("octaves")] public int Octaves { get; set; } = 5;
    [JsonProperty("lacunarity")] public float Lacunarity { get; set; } = 2f;
    [JsonProperty("gain")] public float Gain { get; set; } = 0.5f;
    [JsonProperty("weightedStrength")] public float WeightedStrength { get; set; }
    [JsonProperty("pingPongStrength")] public float PingPongStrength { get; set; } = 2f;
    [JsonProperty("cellularDistanceFunction"), JsonConverter(typeof(StringEnumConverter))] public FastNoiseLite.CellularDistanceFunction CellularDistanceFunction { get; set; } = FastNoiseLite.CellularDistanceFunction.EuclideanSq;
    [JsonProperty("cellularReturnType"), JsonConverter(typeof(StringEnumConverter))] public FastNoiseLite.CellularReturnType CellularReturnType { get; set; } = FastNoiseLite.CellularReturnType.Distance;
    [JsonProperty("cellularJitter")] public float CellularJitter { get; set; } = 1f;
    [JsonProperty("domainWarpType"), JsonConverter(typeof(StringEnumConverter))] public FastNoiseLite.DomainWarpType DomainWarpType { get; set; } = FastNoiseLite.DomainWarpType.OpenSimplex2;
    [JsonProperty("domainWarpAmp")] public float DomainWarpAmp { get; set; } = 1f;

    public FastNoiseLite CreateGenerator(int seed, float frequencyScale = 1f)
    {
        var noise = new FastNoiseLite(seed);
        noise.SetFrequency(Frequency * frequencyScale);
        noise.SetNoiseType(NoiseType);
        noise.SetFractalType(FractalType);
        noise.SetFractalOctaves(Octaves);
        noise.SetFractalLacunarity(Lacunarity);
        noise.SetFractalGain(Gain);
        noise.SetFractalWeightedStrength(WeightedStrength);
        noise.SetFractalPingPongStrength(PingPongStrength);
        noise.SetCellularDistanceFunction(CellularDistanceFunction);
        noise.SetCellularReturnType(CellularReturnType);
        noise.SetCellularJitter(CellularJitter);
        noise.SetDomainWarpType(DomainWarpType);
        noise.SetDomainWarpAmp(DomainWarpAmp);
        return noise;
    }
}
