using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Core;
using MouseLabAvaloniaDesktop.Models.Translated;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;

public partial class ConnectionPropertiesViewModel : WorktopToolViewModel
{
    private ConnectionViewModel? _current;
    private ConnectionViewModel? _observed;
    private ConnectionKinds _kind;
    private string? _control1XText;
    private string? _control1YText;
    private string? _control2XText;
    private string? _control2YText;
    private bool _dirty;
    private bool _loading;

    public ConnectionPropertiesViewModel(ITranslationService translation, WorktopViewModel worktop)
        : base(translation, worktop)
    {
        Load();
    }

    public IReadOnlyList<ConnectionKindOption> KindOptions => Worktop.ConnectionKindOptions;

    public ConnectionKinds Kind
    {
        get => _kind;
        set
        {
            if (SetProperty(ref _kind, value))
            {
                OnDraftChanged();
                OnPropertyChanged(nameof(IsCurved));
                OnPropertyChanged(nameof(SelectedKindOption));
            }
        }
    }

    public ConnectionKindOption? SelectedKindOption
    {
        get => KindOptions.FirstOrDefault(option => option.Kind == Kind);
        set
        {
            if (value is null || value.Kind == Kind)
                return;

            Kind = value.Kind;
        }
    }

    public bool IsCurved => Kind == ConnectionKinds.Curved;

    public string? Control1XText
    {
        get => _control1XText;
        set
        {
            if (SetProperty(ref _control1XText, value))
                OnDraftChanged();
        }
    }

    public string? Control1YText
    {
        get => _control1YText;
        set
        {
            if (SetProperty(ref _control1YText, value))
                OnDraftChanged();
        }
    }

    public string? Control2XText
    {
        get => _control2XText;
        set
        {
            if (SetProperty(ref _control2XText, value))
                OnDraftChanged();
        }
    }

    public string? Control2YText
    {
        get => _control2YText;
        set
        {
            if (SetProperty(ref _control2YText, value))
                OnDraftChanged();
        }
    }

    public bool HasControl1XError => !TryParse(Control1XText, out _);

    public bool HasControl1YError => !TryParse(Control1YText, out _);

    public bool HasControl2XError => !TryParse(Control2XText, out _);

    public bool HasControl2YError => !TryParse(Control2YText, out _);

    public bool HasErrors => HasControl1XError || HasControl1YError
        || HasControl2XError || HasControl2YError;

    public bool HasSelection => _current is not null;

    public bool HasChanges
    {
        get
        {
            if (_current is null || !_dirty || HasErrors
                || !TryGetDraft(out PointD first, out PointD second))
                return false;

            GetCurrentPoints(out PointD currentFirst, out PointD currentSecond);
            return Kind != _current.Kind
                || !Equals(first, currentFirst)
                || !Equals(second, currentSecond);
        }
    }

    protected override void OnWorktopPropertyChanged(string? propertyName)
    {
        if (propertyName == nameof(WorktopViewModel.SelectedConnection)
            || propertyName == nameof(WorktopViewModel.WorktopPosition))
            Load();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _observed is not null)
            _observed.PropertyChanged -= Observed_PropertyChanged;

        base.Dispose(disposing);
    }

    private void Observed_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ConnectionViewModel.Kind)
            or nameof(ConnectionViewModel.Control1)
            or nameof(ConnectionViewModel.Control2)
            && !_dirty)
        {
            Load();
        }
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (_current is null || !TryGetDraft(out PointD first, out PointD second))
            return;

        Worktop.ApplyConnectionProperties(_current, Kind, first, second);
        Load();
    }

    [RelayCommand(CanExecute = nameof(CanReset))]
    private void Reset() => Load();

    private bool CanSave() => HasChanges;

    private bool CanReset() => HasChanges;

    private void Load()
    {
        _loading = true;
        _dirty = false;

        if (_observed is not null)
            _observed.PropertyChanged -= Observed_PropertyChanged;

        _current = Worktop.SelectedConnection;
        _observed = _current;

        if (_observed is not null)
            _observed.PropertyChanged += Observed_PropertyChanged;

        if (_current is null)
        {
            _kind = ConnectionKinds.Straight;
            Control1XText = "0";
            Control1YText = "0";
            Control2XText = "0";
            Control2YText = "0";
        }
        else
        {
            _kind = _current.Kind;
            GetCurrentPoints(out PointD first, out PointD second);
            Control1XText = Format(first.X);
            Control1YText = Format(first.Y);
            Control2XText = Format(second.X);
            Control2YText = Format(second.Y);
        }

        _loading = false;
        OnPropertyChanged(nameof(Kind));
        OnPropertyChanged(nameof(SelectedKindOption));
        OnPropertyChanged(nameof(IsCurved));
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(HasControl1XError));
        OnPropertyChanged(nameof(HasControl1YError));
        OnPropertyChanged(nameof(HasControl2XError));
        OnPropertyChanged(nameof(HasControl2YError));
        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(HasChanges));
        SaveCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
    }

    private void OnDraftChanged()
    {
        if (_loading)
            return;

        _dirty = true;
        OnPropertyChanged(nameof(HasControl1XError));
        OnPropertyChanged(nameof(HasControl1YError));
        OnPropertyChanged(nameof(HasControl2XError));
        OnPropertyChanged(nameof(HasControl2YError));
        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(HasChanges));
        SaveCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
    }

    private bool TryGetDraft(out PointD first, out PointD second)
    {
        first = default;
        second = default;

        if (!TryParse(Control1XText, out double x1) || !TryParse(Control1YText, out double y1)
            || !TryParse(Control2XText, out double x2) || !TryParse(Control2YText, out double y2))
            return false;

        first = new PointD(x1, y1);
        second = new PointD(x2, y2);
        return true;
    }

    private void GetCurrentPoints(out PointD first, out PointD second)
    {
        first = new PointD(
            _current!.Control1.X - Worktop.WorktopPosition,
            _current.Control1.Y - Worktop.WorktopPosition);
        second = new PointD(
            _current.Control2.X - Worktop.WorktopPosition,
            _current.Control2.Y - Worktop.WorktopPosition);
    }

    private static bool Equals(PointD left, PointD right) =>
        left.X.Equals(right.X) && left.Y.Equals(right.Y);

    private static string Format(double value) => value.ToString(CultureInfo.CurrentCulture);

    private static bool TryParse(string? text, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
}
