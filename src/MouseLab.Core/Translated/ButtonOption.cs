using System;
using MouseLabAvaloniaDesktop.Models.Worktop;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.Models.Translated
{
    public sealed class ButtonOption : IDisposable
    {
        public ButtonOption(IObservableLocalizedString displayName, Buttons value)
        {
            DisplayName = displayName;
            Value = value;
        }

        public IObservableLocalizedString DisplayName { get; }

        public Buttons Value { get; }

        public override string ToString() => DisplayName.Value;

        public void Dispose() => (DisplayName as IDisposable)?.Dispose();
    }
}
