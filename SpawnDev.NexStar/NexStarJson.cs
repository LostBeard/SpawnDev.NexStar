using System.Text.Json.Serialization;

namespace SpawnDev.NexStar
{
    /// <summary>How the stored settings are written and read, generated at build time: reading them by reflection does not survive trimming.</summary>
    [JsonSerializable(typeof(CableState))]
    [JsonSerializable(typeof(PointingModel.Saved))]
    internal sealed partial class NexStarJson : JsonSerializerContext;
}
