using System.Text.Json.Serialization;
using Odinson;
using Sekiban.Dcb.Events;

namespace Demo.Stock;

[Json(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
public partial record Received(int Quantity) : IEventPayload;

[Json(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
public partial record Dispatched(int Quantity) : IEventPayload;
