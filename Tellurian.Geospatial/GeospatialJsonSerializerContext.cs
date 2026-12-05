using System.Text.Json.Serialization;
using Tellurian.Geospatial.Surfaces;
using Tellurian.Geospatial.Transformation;

namespace Tellurian.Geospatial;

/// <summary>
/// Source generated <see cref="JsonSerializerContext"/> for the serializable types in this library.
/// Use it for reflection-free JSON serialization, as required by trimmed and Native AOT applications.
/// </summary>
/// <example>
/// <code>
/// var json = JsonSerializer.Serialize(position, GeospatialJsonSerializerContext.Default.Position);
/// var position = JsonSerializer.Deserialize(json, GeospatialJsonSerializerContext.Default.Position);
/// </code>
/// To combine with your own context, add it to the resolver chain:
/// <code>
/// options.TypeInfoResolverChain.Add(GeospatialJsonSerializerContext.Default);
/// </code>
/// </example>
[JsonSerializable(typeof(Angle))]
[JsonSerializable(typeof(Distance))]
[JsonSerializable(typeof(Latitude))]
[JsonSerializable(typeof(Longitude))]
[JsonSerializable(typeof(Position))]
[JsonSerializable(typeof(Position[]))]
[JsonSerializable(typeof(Speed))]
[JsonSerializable(typeof(Stretch))]
[JsonSerializable(typeof(Vector))]
[JsonSerializable(typeof(CircularSurface))]
[JsonSerializable(typeof(PolygonalSurface))]
[JsonSerializable(typeof(EarthEllipsoid))]
[JsonSerializable(typeof(GridCoordinate))]
[JsonSerializable(typeof(MapProjection))]
public sealed partial class GeospatialJsonSerializerContext : JsonSerializerContext;
