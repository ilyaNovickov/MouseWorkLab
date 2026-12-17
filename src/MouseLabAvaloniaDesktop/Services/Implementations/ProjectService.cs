using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.DTO;
using MouseLabAvaloniaDesktop.Models.Settings;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.Services.Implementations.Dock;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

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
internal partial class ProjectJsonContext : JsonSerializerContext
{
}

public class ProjectService
{

    private readonly ModelingEnv _modelingEnv;
    private readonly DockLayoutService _dockLayout;

    public ProjectService(
        UiSettings uiSettings,
        ModelingSettings modelingSettings,
        ModelingEnv modelingEnv,
        DockLayoutService dockLayout)
    {
        UiSettings = uiSettings;
        ModelingSettings = modelingSettings;
        _modelingEnv = modelingEnv;
        _dockLayout = dockLayout;

        //CurrentFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "snapshot.json");
    }

    public string? CurrentFilePath { get; private set; }

    public bool IsLoading { get; private set; } = false;


    public event EventHandler? ProjectLoaded;

    public UiSettings UiSettings { get; }

    public ModelingSettings ModelingSettings { get; }

    private ProjectSnapshot GetProjectSnapshot()
    {
        ProjectSnapshot projectSnapshot = new ProjectSnapshot();

        projectSnapshot.UiSettings = this.UiSettings.ToDto();
        projectSnapshot.ModelingSettings = this.ModelingSettings.ToDto();
        projectSnapshot.Worktop = CreateWorktopDto();
        projectSnapshot.DockLayout = _dockLayout.Serialize();
        projectSnapshot.Mouse = _modelingEnv.Mouse.ToDto();

        return projectSnapshot;
    }

    private WorktopDto CreateWorktopDto()
    {
        var dto = new WorktopDto
        {
            Resolution = _modelingEnv.Worktop.Width,
            Seed = _modelingEnv.Seed
        };

        foreach (WorktopNode node in _modelingEnv.WorktopModel.Nodes)
        {
            dto.Nodes.Add(new NodeDto
            {
                Id = node.Id,
                X = node.X,
                Y = node.Y,
                Label = node.Label,
                MovementSettings = node.MovementSettings.ToDto()
            });
        }

        foreach (WorktopConnection connection in _modelingEnv.WorktopModel.Connections)
        {
            dto.Connections.Add(new ConnectionDto
            {
                SourceId = connection.SourceId,
                TargetId = connection.TargetId,
                Kind = connection.Kind,
                Curvature = connection.Curvature,
                HasManualControlPoints = connection.HasManualControlPoints,
                Control1X = connection.Control1.X,
                Control1Y = connection.Control1.Y,
                Control2X = connection.Control2.X,
                Control2Y = connection.Control2.Y
            });
        }

        return dto;
    }

    private void ApplyWorktopDto(WorktopDto? dto)
    {
        WorktopModel model = _modelingEnv.WorktopModel;
        model.Clear();

        if (dto is not null)
        {
            foreach (NodeDto saved in dto.Nodes)
            {
                WorktopNode node = model.RestoreNode(
                    new WorktopNode(saved.Id, saved.X, saved.Y, saved.Label));

                if (saved.MovementSettings is not null)
                    node.MovementSettings.LoadDto(saved.MovementSettings);
            }

            foreach (ConnectionDto connection in dto.Connections)
            {
                model.RestoreConnection(new WorktopConnection(connection.SourceId, connection.TargetId)
                {
                    Kind = connection.Kind,
                    Curvature = connection.Curvature,
                    HasManualControlPoints = connection.HasManualControlPoints,
                    Control1 = new PointD(connection.Control1X, connection.Control1Y),
                    Control2 = new PointD(connection.Control2X, connection.Control2Y)
                });
            }
        }

        _modelingEnv.GenerateNewWorktop(
            dto?.Resolution ?? ModelingSettings.WorktopResolution,
            dto?.Seed);
        _modelingEnv.RaiseWorktopModelChanged();
    }

    public void Save()
    {
        SaveProject(CurrentFilePath, GetProjectSnapshot());
    }

    public void SaveTo(string filePath)
    {
        SaveProject(filePath, GetProjectSnapshot());
        CurrentFilePath = filePath;
    }

    public static void SaveProject(string? filePath, ProjectSnapshot snapshot)
    {
        if (!File.Exists(filePath))
            throw new Exception("File doesn't exist");

        string json = JsonSerializer.Serialize(snapshot, ProjectJsonContext.Default.ProjectSnapshot);
        File.WriteAllText(filePath, json);
    }

    public void Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new Exception("File doesn't exist");

        string json = File.ReadAllText(filePath);
        ProjectSnapshot? dto = JsonSerializer.Deserialize(json, ProjectJsonContext.Default.ProjectSnapshot);

        IsLoading = true;

        if (dto is not null)
        {
            this.UiSettings.LoadDto(dto.UiSettings ?? new UiSettingsDto());
            this.ModelingSettings.LoadDto(dto.ModelingSettings ?? new ModelingSettingsDto());
        }

        ApplyWorktopDto(dto?.Worktop);
        _modelingEnv.Mouse.LoadDto(dto?.Mouse ?? new MouseDto());

        this.ModelingSettings.ValidateProperties();

        _dockLayout.Restore(dto?.DockLayout);

        CurrentFilePath = filePath;

        IsLoading = false;

        ProjectLoaded?.Invoke(this, EventArgs.Empty);
    }
}
