using System;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Core;
using MouseLabAvaloniaDesktop.Models.Worktop;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;

public partial class ConnectionViewModel : ViewModelBase, IDisposable
{
    public ConnectionViewModel(NodeViewModel source, NodeViewModel target)
    {
        Source = source;
        Target = target;

        // Подписка на изменение позиций узлов
        Source.PropertyChanged += OnNodePropertyChanged;
        Target.PropertyChanged += OnNodePropertyChanged;

        Recompute();
    }

    #region Properties
    /// <summary>
    /// Узел от куда идёт соединение
    /// </summary>
    public NodeViewModel Source { get; }

    /// <summary>
    /// Узел к которому идёт соединение
    /// </summary>
    public NodeViewModel Target { get; }

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private bool _canInteract;

    [ObservableProperty]
    private bool _canDelete;

    [ObservableProperty]
    private ConnectionKinds _kind;

    [ObservableProperty]
    private double _curvature = 0.5;

    // Чистые данные
    [ObservableProperty]
    private PointD _start;

    [ObservableProperty]
    private PointD _end;

    [ObservableProperty]
    private PointD _control1;

    [ObservableProperty]
    private PointD _control2;

    // Для стрелки: откуда идёт касательная к концу
    [ObservableProperty]
    private PointD _arrowFrom;

    [ObservableProperty]
    private PointD _arrowTo;

    private bool _manualControlPoints;

    public bool HasManualControlPoints => _manualControlPoints;

    public bool ShowHandles => IsSelected && Kind == ConnectionKinds.Curved;
    #endregion

    #region OnPropertiesChangedMethods
    partial void OnKindChanged(ConnectionKinds value)
    {
        Recompute();
        OnPropertyChanged(nameof(ShowHandles));
    }

    partial void OnCurvatureChanged(double value) => Recompute();

    partial void OnIsSelectedChanged(bool value) =>
        OnPropertyChanged(nameof(ShowHandles));
    #endregion

    #region PublicMethods
    public void SetControlPoint(int index, PointD point)
    {
        if (Kind != ConnectionKinds.Curved)
            return;

        if (index == 0)
            Control1 = point;
        else if (index == 1)
            Control2 = point;
        else
            return;

        _manualControlPoints = true;
        Recompute();
    }

    public void Dispose()
    {
        Source.PropertyChanged -= OnNodePropertyChanged;
        Target.PropertyChanged -= OnNodePropertyChanged;
    }

    public object ToModel()
    {
        return new object();
    }
    #endregion

    #region PrivateMethods

    private void SetCurvedArrow(PointD start, PointD targetCenter, PointD end, double nodeRadius)
    {
        const double arrowDirectionLength = 10d;
        double radiusSquared = nodeRadius * nodeRadius;

        double CircleDistance(double t)
        {
            PointD point = ConnectionGeometry.BezierPoint(start, Control1, Control2, end, t);
            double dx = point.X - targetCenter.X;
            double dy = point.Y - targetCenter.Y;
            return dx * dx + dy * dy - radiusSquared;
        }

        double crossing = -1d;
        double previousT = 0d;
        double previousDistance = CircleDistance(0d);

        for (int i = 1; i <= 32; i++)
        {
            double t = i / 32d;
            double distance = CircleDistance(t);

            if (previousDistance >= 0d && distance < 0d)
            {
                double low = previousT;
                double high = t;

                for (int j = 0; j < 24; j++)
                {
                    double middle = (low + high) * 0.5d;
                    if (CircleDistance(middle) >= 0d)
                        low = middle;
                    else
                        high = middle;
                }

                crossing = (low + high) * 0.5d;
            }

            previousT = t;
            previousDistance = distance;
        }

        PointD tip;
        PointD direction;

        if (crossing >= 0d)
        {
            tip = ConnectionGeometry.BezierPoint(start, Control1, Control2, end, crossing);
            direction = ConnectionGeometry.BezierTangent(start, Control1, Control2, end, crossing);
        }
        else
        {
            double vx = targetCenter.X - end.X;
            double vy = targetCenter.Y - end.Y;
            double length = Math.Sqrt(vx * vx + vy * vy);
            if (length < 1e-6)
            {
                vx = 1d;
                vy = 0d;
                length = 1d;
            }

            direction = new PointD(vx / length, vy / length);
            tip = new PointD(targetCenter.X - direction.X * nodeRadius,
                             targetCenter.Y - direction.Y * nodeRadius);
        }

        double directionLength = Math.Sqrt(direction.X * direction.X + direction.Y * direction.Y);
        if (directionLength < 1e-6)
        {
            direction = new PointD(1d, 0d);
            directionLength = 1d;
        }

        var unit = new PointD(direction.X / directionLength, direction.Y / directionLength);
        if (unit.X * (targetCenter.X - tip.X) + unit.Y * (targetCenter.Y - tip.Y) < 0d)
            unit = new PointD(-unit.X, -unit.Y);

        ArrowFrom = new PointD(tip.X - unit.X * arrowDirectionLength,
                               tip.Y - unit.Y * arrowDirectionLength);
        ArrowTo = tip;
    }

    /// <summary>
    /// Если узел переместился, то пересчитать соединение
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnNodePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(NodeViewModel.X) or nameof(NodeViewModel.Y))
            Recompute();
    }

    /// <summary>
    /// Перерасчёт геометрии соединения
    /// </summary>
    private void Recompute()
    {
        const double nodeRadius = NodeViewModel.DefaultSize / 2d;
        const double arrowDirectionLength = 10d;

        var sourceCenter = new PointD(Source.X + nodeRadius, Source.Y + nodeRadius);
        var targetCenter = new PointD(Target.X + nodeRadius, Target.Y + nodeRadius);

        ConnectionPath path = ConnectionGeometry.Build(sourceCenter, targetCenter, Kind, Curvature);

        Start = path.Start;
        End = path.End;
        if (!_manualControlPoints)
        {
            Control1 = path.Control1;
            Control2 = path.Control2;
        }

        double dx = targetCenter.X - sourceCenter.X;
        double dy = targetCenter.Y - sourceCenter.Y;
        double len = Math.Sqrt(dx * dx + dy * dy);
        double ux = len > 0d ? dx / len : 1d;
        double uy = len > 0d ? dy / len : 0d;

        if (len < nodeRadius * 2d)
        {
            if (Kind == ConnectionKinds.Curved)
            {
                SetCurvedArrow(Start, targetCenter, End, nodeRadius);
            }
            else
            {
                ArrowFrom = new PointD(targetCenter.X - ux * arrowDirectionLength,
                                       targetCenter.Y - uy * arrowDirectionLength);
                ArrowTo = targetCenter;
            }

            return;
        }

        PointD arrowTip = new(targetCenter.X - ux * nodeRadius, targetCenter.Y - uy * nodeRadius);

        if (Kind == ConnectionKinds.Curved)
        {
            SetCurvedArrow(Start, targetCenter, End, nodeRadius);
        }
        else
        {
            ArrowFrom = new PointD(arrowTip.X - ux * arrowDirectionLength,
                                   arrowTip.Y - uy * arrowDirectionLength);
            ArrowTo = arrowTip;
        }
    }

    #endregion


}


