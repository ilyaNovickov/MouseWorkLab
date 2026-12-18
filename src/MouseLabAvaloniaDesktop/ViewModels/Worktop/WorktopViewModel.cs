using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Mouse;
using MouseLabAvaloniaDesktop.Models.Settings;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.Services.Implementations;
using ProTranslate;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using System.ComponentModel;
using System.Collections.Specialized;
using Avalonia.Controls.PanAndZoom;
using Vector = Avalonia.Vector;
using System.Linq;
using System.Diagnostics;
using MouseLabAvaloniaDesktop.Models.Core;
using MouseLabAvaloniaDesktop.Models.Translated;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop
{
    public partial class WorktopViewModel : TranslatedViewModelBase
    {
        public const int MaxNodes = 1024;
        private const double Marging = 0.10d;

        private readonly ModelingEnv _modelingEnv;
        private readonly ModelingSettings _modelingSettings;
        private readonly List<ConnectionKindOption> connectionKindOptions;

        public WorktopViewModel(
            ITranslationService translation,
            ModelingEnv modelingEnv,
            ModelingSettings modelingSettings
            ) : base(translation)
        {
            ;
            _modelingEnv = modelingEnv;
            _modelingSettings = modelingSettings;

            connectionKindOptions =
            [
                new ConnectionKindOption(Strings.Observe_WorktopConnectionKindStraight(), ConnectionKinds.Straight),
                new ConnectionKindOption(Strings.Observe_WorktopConnectionKindCurved(), ConnectionKinds.Curved)
            ];

            _modelingEnv.WorktopModelChanged += ModelingEnv_WorktopModelChanged;

            _modelingSettings.PropertyChanged += _modelingSettings_PropertyChanged;

            OnSeedChanged();
            OnWorktopChanged();
        }

        #region Properties
        public string? Seed
        {
            get;
            set
            {
                if (SetProperty(ref field, value))
                {
                    OnSeedChanged();
                }

            }
        }

        private int? parsedSeed;

        public bool IsSeedInvalid => !string.IsNullOrWhiteSpace(Seed) && parsedSeed is null;

        public bool IsNeedGeneration =>
            (parsedSeed is not null && parsedSeed != _modelingEnv.Seed)
            || _modelingEnv.Worktop.Width != _modelingSettings.WorktopResolution;

        // использовать double ?
        [ObservableProperty]
        public partial int WorktopPosition
        {
            get;
            private set;
        }

        public IReadOnlyMatrix Worktop
        {
            get => _modelingEnv.Worktop;
        }

        public VirtualMouse Mouse => _modelingEnv.Mouse;

        public int AvailableResolution
        {
            get;
            private set
            {
                if (SetProperty(ref field, value))
                {
                    //WorktopCanvasViewModel.SetCanvasDiff(field, _modelingEnv.Worktop.Size.Width);
                }
            }
        }

        [ObservableProperty]
        private WorkspaceMode workspaceMode = WorkspaceMode.Add;

        [ObservableProperty]
        private NodeViewModel? selectedNode;

        [ObservableProperty]
        private ConnectionViewModel? selectedConnection;

        [ObservableProperty]
        private ButtonName panButton = ButtonName.Middle;

        public IReadOnlyList<ConnectionKindOption> ConnectionKindOptions => connectionKindOptions;

        public bool HasSelectedConnection => SelectedConnection is not null;

        public bool IsPanOnlyMode
        {
            get => WorkspaceMode == WorkspaceMode.PanOnly;
            set
            {
                if (value)
                    SetMode(WorkspaceMode.PanOnly);
            }
        }

        public bool IsSelectAndMoveMode
        {
            get => WorkspaceMode == WorkspaceMode.SelectAndMove;
            set
            {
                if (value)
                    SetMode(WorkspaceMode.SelectAndMove);
            }
        }

        public bool IsDeleteMode
        {
            get => WorkspaceMode == WorkspaceMode.Delete;
            set
            {
                if (value)
                    SetMode(WorkspaceMode.Delete);
            }
        }

        public bool IsAddMode
        {
            get => WorkspaceMode == WorkspaceMode.Add;
            set
            {
                if (value)
                    SetMode(WorkspaceMode.Add);
            }
        }

        public ConnectionKindOption? SelectedConnectionKindOption
        {
            get => SelectedConnection is null
                ? null
                : connectionKindOptions.FirstOrDefault(option => option.Kind == SelectedConnection.Kind);
            set
            {
                if (value is null || SelectedConnection is null || SelectedConnection.Kind == value.Kind)
                    return;

                SelectedConnection.Kind = value.Kind;
                _modelingEnv.WorktopModel.SetConnectionKind(SelectedConnection.Source.Id, value.Kind);
                OnPropertyChanged();
            }
        }
        #endregion

        #region OnPropertiesChanged
        private void OnSeedChanged()
        {
            bool isEmpty = string.IsNullOrWhiteSpace(Seed);
            parsedSeed = !isEmpty && int.TryParse(Seed, out int value) ? value : null;

            OnPropertyChanged(nameof(IsSeedInvalid));
            OnPropertyChanged(nameof(IsNeedGeneration));
        }

        public event EventHandler? WorktopChanged;

        private void OnWorktopChanged()
        {
            OnPropertyChanged(nameof(IsNeedGeneration));

            int diff = (int)(_modelingEnv.Worktop.Size.Width * Marging);

            AvailableResolution = _modelingEnv.Worktop.Width + (2 * diff);
            WorktopPosition = diff;

            RefreshNodePositions();
            OnPropertyChanged(nameof(Worktop));
            WorktopChanged?.Invoke(this, EventArgs.Empty);
        }

        partial void OnWorkspaceModeChanged(WorkspaceMode value)
        {
            OnPropertyChanged(nameof(IsPanOnlyMode));
            OnPropertyChanged(nameof(IsSelectAndMoveMode));
            OnPropertyChanged(nameof(IsDeleteMode));
            OnPropertyChanged(nameof(IsAddMode));
        }

        partial void OnSelectedConnectionChanged(ConnectionViewModel? value)
        {
            OnPropertyChanged(nameof(SelectedConnectionKindOption));
            OnPropertyChanged(nameof(HasSelectedConnection));
        }
        #endregion

        #region Commands
        [RelayCommand]
        private async Task GenerateWorktop()
        {
            Stopwatch sw = new();
            sw.Start();

            await Task.Run(() =>
            {
                _modelingEnv.GenerateNewWorktop(
                    _modelingSettings.WorktopResolution,
                    parsedSeed);
            });

            sw.Stop();
            Debug.WriteLine($"Generated new worktop : {sw.ElapsedMilliseconds} ms");

            OnWorktopChanged();
        }

        [RelayCommand]
        public void SetMode(WorkspaceMode mode)
        {
            WorkspaceMode = mode;
            PanButton = mode == WorkspaceMode.PanOnly ? ButtonName.Left : ButtonName.Middle;

            bool canInteract = mode == WorkspaceMode.SelectAndMove;
            bool canDelete = mode == WorkspaceMode.Delete;

            foreach (NodeViewModel node in Nodes)
            {
                node.CanInteract = canInteract;
                node.CanDelete = canDelete;
            }

            foreach (ConnectionViewModel connection in Connections)
            {
                connection.CanInteract = canInteract;
                connection.CanDelete = canDelete;
            }

            if (!canInteract)
                ClearSelection();
        }
        #endregion

        #region EventHandlers
        private void _modelingSettings_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ModelingSettings.WorktopResolution))
                OnPropertyChanged(nameof(IsNeedGeneration));
        }

        private void ModelingEnv_WorktopModelChanged(object? sender, EventArgs e)
        {
            OnWorktopChanged();
            RebuildFromModel();
        }

        #endregion

        #region Nodes       

        private readonly ObservableCollection<NodeViewModel> _nodes = new();

        public IReadOnlyCollection<NodeViewModel> Nodes => _nodes;

        [RelayCommand]
        private void AddNode(Point point) =>
            AddNodeAt(point.X - WorktopPosition, point.Y - WorktopPosition);

        public void AddNodeAt(int centerX, int centerY)
        {
            if (Nodes.Count >= MaxNodes)
                return;

            WorktopNode node = _modelingEnv.WorktopModel.AddNode(centerX, centerY, Nodes.Count.ToString());

            NodeViewModel nodeViewModel = new(node.Id,
                        centerX + WorktopPosition - (NodeViewModel.DefaultSize / 2),
                        centerY + WorktopPosition - (NodeViewModel.DefaultSize / 2),
                        node.Label)
            {
                CanInteract = WorkspaceMode == WorkspaceMode.SelectAndMove,
                CanDelete = WorkspaceMode == WorkspaceMode.Delete
            };

            NodeViewModel? previous = _nodes.LastOrDefault();
            _nodes.Add(nodeViewModel);

            if (previous is not null)
            {
                AddConnection(previous, nodeViewModel);
                _modelingEnv.WorktopModel.Connect(previous.Id, nodeViewModel.Id);
            }
        }

        public void AddNodeToEnd()
        {
            WorktopNode? last = _modelingEnv.WorktopModel.GetOrderedNodes().LastOrDefault();
            AddNodeAt(last is null ? 0 : last.X + 32, last is null ? 0 : last.Y);
        }

        public void DeleteNode(NodeViewModel node)
        {
            if (WorkspaceMode != WorkspaceMode.Delete || !Nodes.Contains(node))
                return;

            DeleteNodeFromTool(node);
        }

        public void DeleteNodeFromTool(NodeViewModel node)
        {
            if (!Nodes.Contains(node))
                return;

            ClearSelection();
            _modelingEnv.WorktopModel.RemoveNode(node.Id);
            RebuildFromModel();
        }

        public void SetNodeCenter(NodeViewModel node, int centerX, int centerY)
        {
            if (!Nodes.Contains(node))
                return;

            node.X = centerX + WorktopPosition - (node.Width / 2);
            node.Y = centerY + WorktopPosition - (node.Height / 2);
            _modelingEnv.WorktopModel.MoveNode(node.Id, centerX, centerY);
        }

        public void MoveNodeFromOrigin(NodeViewModel node, int originX, int originY, Vector offset)
        {
            if (WorkspaceMode != WorkspaceMode.SelectAndMove)
                return;

            node.X = originX + (int)Math.Round(offset.X);
            node.Y = originY + (int)Math.Round(offset.Y);

            _modelingEnv.WorktopModel.MoveNode(
                node.Id,
                node.X - WorktopPosition + (node.Width / 2),
                node.Y - WorktopPosition + (node.Height / 2));
        }

        public void SelectNode(NodeViewModel node)
        {
            if (WorkspaceMode != WorkspaceMode.SelectAndMove || SelectedNode == node)
                return;

            ClearConnectionSelection();

            if (SelectedNode is not null)
                SelectedNode.IsSelected = false;

            SelectedNode = node;
            node.IsSelected = true;
        }

        public MovementProperties? GetMovementSettings(NodeViewModel node) =>
            Nodes.Contains(node)
                ? _modelingEnv.WorktopModel.FindNode(node.Id)?.MovementSettings
                : null;

        public void ApplyMovementSettings(
            NodeViewModel node, double initialSpeed, double acceleration, int delayMs,
            int wheelBeforeMovement, bool isRaised)
        {
            if (!Nodes.Contains(node))
                return;

            MovementProperties? settings = _modelingEnv.WorktopModel.FindNode(node.Id)?.MovementSettings;
            if (settings is null)
                return;

            settings.TrySetInitialSpeed(initialSpeed);
            settings.TrySetAcceleration(acceleration);
            settings.TrySetDelayMs(delayMs);
            settings.WheelBeforeMovement = wheelBeforeMovement;
            settings.IsRaised = isRaised;
        }

        public bool AddMovementAction(NodeViewModel node, ButtonEventAction action)
        {
            if (!Nodes.Contains(node))
                return false;

            return _modelingEnv.WorktopModel.FindNode(node.Id)?.MovementSettings.AddAction(action) ?? false;
        }

        public bool RemoveMovementAction(NodeViewModel node, ButtonEventAction action)
        {
            if (!Nodes.Contains(node))
                return false;

            return _modelingEnv.WorktopModel.FindNode(node.Id)?.MovementSettings.RemoveAction(action) ?? false;
        }

        public bool IsActionListTruncated(NodeViewModel node) =>
            Nodes.Contains(node) && _modelingEnv.WorktopModel.IsActionListTruncated(
                node.Id, _modelingEnv.Mouse.NativeSensorResolutionPpi);

        public double GetFinalSpeed(NodeViewModel node) =>
            Nodes.Contains(node)
                ? _modelingEnv.WorktopModel.GetFinalSpeed(
                    node.Id, _modelingEnv.Mouse.NativeSensorResolutionPpi)
                : 0d;

        public double GetEstimatedMovementTimeMs(NodeViewModel node) =>
            Nodes.Contains(node)
                ? _modelingEnv.WorktopModel.GetEstimatedMovementTimeMs(
                    node.Id, _modelingEnv.Mouse.NativeSensorResolutionPpi)
                : 0d;

        private void RebuildFromModel()
        {
            ClearSelection();

            foreach (ConnectionViewModel connection in _connections.ToArray())
                RemoveConnection(connection);

            _nodes.Clear();

            var map = new Dictionary<Guid, NodeViewModel>();
            foreach (WorktopNode node in _modelingEnv.WorktopModel.Nodes)
            {
                var viewModel = new NodeViewModel(
                    node.Id,
                    node.X + WorktopPosition - (NodeViewModel.DefaultSize / 2),
                    node.Y + WorktopPosition - (NodeViewModel.DefaultSize / 2),
                    node.Label)
                {
                    CanInteract = WorkspaceMode == WorkspaceMode.SelectAndMove,
                    CanDelete = WorkspaceMode == WorkspaceMode.Delete
                };
                map.Add(node.Id, viewModel);
                _nodes.Add(viewModel);
            }

            foreach (WorktopConnection link in _modelingEnv.WorktopModel.Connections)
            {
                if (!map.TryGetValue(link.SourceId, out NodeViewModel? source)
                    || !map.TryGetValue(link.TargetId, out NodeViewModel? target))
                    continue;

                var connection = new ConnectionViewModel(source, target)
                {
                    Kind = link.Kind,
                    Curvature = link.Curvature,
                    CanInteract = WorkspaceMode == WorkspaceMode.SelectAndMove,
                    CanDelete = WorkspaceMode == WorkspaceMode.Delete
                };

                if (link.HasManualControlPoints && link.Kind == ConnectionKinds.Curved)
                {
                    connection.SetControlPoint(0, new PointD(
                        link.Control1.X + WorktopPosition, link.Control1.Y + WorktopPosition));
                    connection.SetControlPoint(1, new PointD(
                        link.Control2.X + WorktopPosition, link.Control2.Y + WorktopPosition));
                }

                _connections.Add(connection);
            }
        }

        private void RefreshNodePositions()
        {
            foreach (NodeViewModel node in _nodes)
            {
                WorktopNode? modelNode = _modelingEnv.WorktopModel.FindNode(node.Id);
                if (modelNode is null)
                    continue;

                node.X = modelNode.X + WorktopPosition - (node.Width / 2);
                node.Y = modelNode.Y + WorktopPosition - (node.Height / 2);
            }
        }

        #endregion


        #region Connectionds
        private readonly ObservableCollection<ConnectionViewModel> _connections = new();

        public IReadOnlyCollection<ConnectionViewModel> Connections => _connections;

        private void RemoveConnection(ConnectionViewModel? connection)
        {
            if (connection is null)
                return;

            _connections.Remove(connection);
            connection.Dispose();
        }

        private void AddConnection(NodeViewModel source, NodeViewModel target)
        {
            var conn = new ConnectionViewModel(source, target)
            {
                CanInteract = WorkspaceMode == WorkspaceMode.SelectAndMove,
                CanDelete = WorkspaceMode == WorkspaceMode.Delete
            };
            _connections.Add(conn);
        }

        public void SelectConnection(ConnectionViewModel connection)
        {
            if (WorkspaceMode != WorkspaceMode.SelectAndMove || SelectedConnection == connection)
                return;

            ClearSelection();

            SelectedConnection = connection;
            connection.IsSelected = true;
        }

        public void SetConnectionControlPoint(ConnectionViewModel connection, int index, PointD point)
        {
            if (WorkspaceMode != WorkspaceMode.SelectAndMove
                || SelectedConnection != connection
                || connection.Kind != ConnectionKinds.Curved)
                return;

            connection.SetControlPoint(index, point);

            var imagePoint = new PointD(point.X - WorktopPosition, point.Y - WorktopPosition);
            _modelingEnv.WorktopModel.SetControlPoint(connection.Source.Id, index, imagePoint);
        }

        public void ApplyConnectionProperties(
            ConnectionViewModel connection, ConnectionKinds kind, PointD control1, PointD control2)
        {
            if (!Connections.Contains(connection))
                return;

            connection.Kind = kind;
            _modelingEnv.WorktopModel.SetConnectionKind(connection.Source.Id, kind);

            if (kind == ConnectionKinds.Curved)
            {
                connection.SetControlPoint(0, new PointD(
                    control1.X + WorktopPosition, control1.Y + WorktopPosition));
                connection.SetControlPoint(1, new PointD(
                    control2.X + WorktopPosition, control2.Y + WorktopPosition));
                _modelingEnv.WorktopModel.SetControlPoint(connection.Source.Id, 0, control1);
                _modelingEnv.WorktopModel.SetControlPoint(connection.Source.Id, 1, control2);
            }

            OnPropertyChanged(nameof(SelectedConnectionKindOption));
        }

        private void ClearConnectionSelection()
        {
            if (SelectedConnection is null)
                return;

            SelectedConnection.IsSelected = false;
            SelectedConnection = null;
        }

        public void ClearSelection()
        {
            ClearConnectionSelection();

            if (SelectedNode is null)
                return;

            SelectedNode.IsSelected = false;
            SelectedNode = null;
        }
        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _modelingEnv.WorktopModelChanged -= ModelingEnv_WorktopModelChanged;
                _modelingSettings.PropertyChanged -= _modelingSettings_PropertyChanged;
                foreach (ConnectionKindOption option in connectionKindOptions)
                    option.Dispose();
            }

            base.Dispose(disposing);
        }

        public void OnCanvasPressed(Point point)
        {
            if (WorkspaceMode == WorkspaceMode.Add)
                AddNode(point);
            else
                ClearSelection();
        }
    }
}
