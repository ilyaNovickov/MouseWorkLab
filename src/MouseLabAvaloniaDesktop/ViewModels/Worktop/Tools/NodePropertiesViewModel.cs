using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;

public partial class NodePropertiesViewModel : WorktopToolViewModel
{
    private NodeViewModel? _current;
    private string? _xText;
    private string? _yText;
    private bool _loading;

    public NodePropertiesViewModel(ITranslationService translation, WorktopViewModel worktop)
        : base(translation, worktop)
    {
        Load();
    }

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

    public bool HasErrors => HasXError || HasYError;

    public bool HasSelection => _current is not null;

    public bool HasChanges
    {
        get
        {
            if (_current is null || HasErrors || !TryParse(XText, out int x) || !TryParse(YText, out int y))
                return false;

            GetCurrentCenter(out int currentX, out int currentY);
            return x != currentX || y != currentY;
        }
    }

    protected override void OnWorktopPropertyChanged(string? propertyName)
    {
        if (propertyName == nameof(WorktopViewModel.SelectedNode))
            Load();
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (_current is null || !TryParse(XText, out int x) || !TryParse(YText, out int y))
            return;

        Worktop.SetNodeCenter(_current, x, y);
        Load();
    }

    private bool CanSave() => HasChanges;

    private void Load()
    {
        _loading = true;
        _current = Worktop.SelectedNode;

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
    }

    private void OnDraftChanged()
    {
        if (_loading)
            return;

        OnPropertyChanged(nameof(HasXError));
        OnPropertyChanged(nameof(HasYError));
        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(HasChanges));
        SaveCommand.NotifyCanExecuteChanged();
    }

    private void GetCurrentCenter(out int x, out int y)
    {
        x = _current!.X - Worktop.WorktopPosition + (_current.Width / 2);
        y = _current.Y - Worktop.WorktopPosition + (_current.Height / 2);
    }

    private static bool TryParse(string? text, out int value) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out value);
}
