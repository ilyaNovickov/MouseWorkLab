using Dock.Model.Mvvm.Controls;
using Dock.Serializer.SystemTextJson;

[assembly: DockJsonSourceGeneration]
[assembly: DockJsonSerializable(typeof(RootDock))]
[assembly: DockJsonSerializable(typeof(ProportionalDock))]
[assembly: DockJsonSerializable(typeof(DocumentDock))]
[assembly: DockJsonSerializable(typeof(ToolDock))]
[assembly: DockJsonSerializable(typeof(Tool))]
[assembly: DockJsonSerializable(typeof(Document))]
[assembly: DockJsonSerializable(typeof(ProportionalDockSplitter))]
