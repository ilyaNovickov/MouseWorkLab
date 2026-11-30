using CommunityToolkit.Mvvm.Input;
using Dock.Model.Controls;
using MouseLabAvaloniaDesktop.Services.Abstractions;
using MouseLabAvaloniaDesktop.Services.Implementations;
using MouseLabAvaloniaDesktop.Services.Implementations.Dock;
using ProTranslate;
using System;
using System.Threading.Tasks;

namespace MouseLabAvaloniaDesktop.ViewModels
{
    public partial class MenuViewModel : TranslatedViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly ProjectFileService _projectFileService;
        private readonly DockFactory _dockFactory;

        public MenuViewModel(ITranslationService translation,
            IDialogService dialogService,
            ProjectFileService projectFileService,
            DockFactory dockFactory) : base(translation)
        {
            _dialogService = dialogService;
            _projectFileService = projectFileService;
            _dockFactory = dockFactory;
            _dockFactory.WorktopOpenChanged += DockFactory_WorktopOpenChanged;
        }

        private void DockFactory_WorktopOpenChanged(object? sender, EventArgs e) =>
            OpenWorktopCommand.NotifyCanExecuteChanged();

        public event Action<IRootDock>? LayoutResetRequested;

        [RelayCommand]
        private Task CreateProject() =>
            _projectFileService.CreateAsync(
                Strings.FileDialogSaveProjectTitle, Strings.FileDialogJsonFilter);

        [RelayCommand]
        private Task SaveProject() =>
            _projectFileService.SaveAsync(
                Strings.FileDialogSaveProjectTitle, Strings.FileDialogJsonFilter);

        [RelayCommand]
        private Task LoadProject() =>
            _projectFileService.LoadAsync(Strings.FileDialogOpenProjectTitle,
                Strings.FileDialogJsonFilter);

        [RelayCommand]
        private void ShowSettings() => _dialogService.Show<SettingsWindowViewModel>();

        [RelayCommand(CanExecute = nameof(CanOpenWorktop))]
        private void OpenWorktop() => _dockFactory.OpenWorktop();

        private bool CanOpenWorktop() => !_dockFactory.IsWorktopOpen;

        [RelayCommand]
        private void ResetLayout()
        {
            IRootDock layout = _dockFactory.ResetLayout();
            LayoutResetRequested?.Invoke(layout);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _dockFactory.WorktopOpenChanged -= DockFactory_WorktopOpenChanged;

            base.Dispose(disposing);
        }
    }
}
