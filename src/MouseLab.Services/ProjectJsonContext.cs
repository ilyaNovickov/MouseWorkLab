using System;
using System.Text.Json.Serialization;
using MouseLabAvaloniaDesktop.Models.DTO;
using MouseLabAvaloniaDesktop.Models.Worktop;

namespace MouseLabAvaloniaDesktop.Services.Implementations;

[JsonSerializable(typeof(ProjectSnapshot))]
[JsonSerializable(typeof(UiSettingsDto))]
[JsonSerializable(typeof(ModelingSettingsDto))]
[JsonSerializable(typeof(WorktopDto))]
[JsonSerializable(typeof(NodeDto))]
[JsonSerializable(typeof(MovementPropertiesDto))]
[JsonSerializable(typeof(ButtonEventActionDto))]
[JsonSerializable(typeof(Buttons))]
[JsonSerializable(typeof(ButtonActions))]
[JsonSerializable(typeof(ConnectionDto))]
[JsonSerializable(typeof(ConnectionKinds))]
[JsonSerializable(typeof(MouseDto))]
[JsonSourceGenerationOptions(
WriteIndented = true,                    // красивый вывод
PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
)]
public partial class ProjectJsonContext : JsonSerializerContext
{
}
