using System;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.Models.Translated;

public sealed class ConnectionKindOption : IDisposable
{
    public ConnectionKindOption(IObservableLocalizedString name, ConnectionKinds kind)
    {
        DisplayName = name;
        Kind = kind;
    }

    public IObservableLocalizedString DisplayName { get; }

    public ConnectionKinds Kind { get; }

    public override string ToString() => DisplayName.Value;

    public void Dispose()
    {
        (DisplayName as IDisposable)?.Dispose();
    }
}
