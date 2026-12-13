using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;

public partial class NodePropertiesViewModel : WorktopToolViewModel
{
    private readonly MovementPropertiesViewModel _movement;

    private NodeViewModel? _current;
    private NodeViewModel? _observed;
    private string? _xText;
    private string? _yText;
    private bool _dirty;
    private bool _loading;

    public NodePropertiesViewModel(ITranslationService translation, WorktopViewModel worktop)
        : base(translation, worktop)
    {
        _movement = new MovementPropertiesViewModel(translation, worktop);
        _movement.PropertyChanged += Movement_PropertyChanged;
        Load();
    }

    public MovementPropertiesViewModel MovementProperties => _movement;

    public string? XText
    {
        get => _xText;
        set
        {
            if (SetProperty(ref _xText, value))
                OnDraftChanged();
        }
    }

    public string? YText
    {
        get => _yText;
        set
        {
            if (SetProperty(ref _yText, value))
                OnDraftChanged();
        }
    }

    public bool HasXError => !TryParse(XText, out _);

    public bool HasYError => !TryParse(YText, out _);

    public bool HasErrors => HasXError || HasYError || _movement.HasErrors;

    public bool HasSelection => _current is not null;

    public bool HasChanges
    {
        get
        {
            if (_current is null || HasErrors)
                return false;

            if (_movement.HasChanges)
                return true;

            if (!_dirty || !TryParse(XText, out int x) || !TryParse(YText, out int y))
                return false;

            GetCurrentCenter(out int currentX, out int currentY);
            return x != currentX || y != currentY;
        }
    }

    protected override void OnWorktopPropertyChanged(string? propertyName)
    {
        if (propertyName == nameof(WorktopViewModel.SelectedNode)
            || propertyName == nameof(WorktopViewModel.WorktopPosition))
            Load();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_observed is not null)
                _observed.PropertyChanged -= Observed_PropertyChanged;

            _movement.PropertyChanged -= Movement_PropertyChanged;
            _movement.Dispose();
        }

        base.Dispose(disposing);
    }

    private void Movement_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(HasChanges));
        SaveCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
    }

    private void Observed_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(NodeViewModel.X) or nameof(NodeViewModel.Y)
            && !_dirty)
        {
            Load();
        }
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (_current is null || !TryParse(XText, out int x) || !TryParse(YText, out int y))
            return;

        Worktop.SetNodeCenter(_current, x, y);

        if (_movement.HasChanges)
            _movement.SaveCommand.Execute(null);

        Load();
    }

    [RelayCommand(CanExecute = nameof(CanReset))]
    private void Reset()
    {
        _movement.ResetCommand.Execute(null);
        Load();
    }

    private bool CanSave() => HasChanges;

    private bool CanReset() => HasChanges;

    private void Load()
    {
        _loading = true;
        _dirty = false;

        if (_observed is not null)
            _observed.PropertyChanged -= Observed_PropertyChanged;

        _current = Worktop.SelectedNode;
        _observed = _current;

        if (_observed is not null)
            _observed.PropertyChanged += Observed_PropertyChanged;

        if (_current is null)
        {
            XText = "0";
            YText = "0";
        }
        else
        {
            GetCurrentCenter(out int x, out int y);
            XText = x.ToString(CultureInfo.CurrentCulture);
            YText = y.ToString(CultureInfo.CurrentCulture);
        }

        _loading = false;
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(HasXError));
        OnPropertyChanged(nameof(HasYError));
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
        OnPropertyChanged(nameof(HasXError));
        OnPropertyChanged(nameof(HasYError));
        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(HasChanges));
        SaveCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
    }

    private void GetCurrentCenter(out int x, out int y)
    {
        x = _current!.X - Worktop.WorktopPosition + (_current.Width / 2);
        y = _current.Y - Worktop.WorktopPosition + (_current.Height / 2);
    }

    private static bool TryParse(string? text, out int value) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value);
}
