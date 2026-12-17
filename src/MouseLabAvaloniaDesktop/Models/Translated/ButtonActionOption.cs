using System;
using MouseLabAvaloniaDesktop.Models.Worktop;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.Models.Translated
{
    public sealed class ButtonActionOption : IDisposable
    {
        public ButtonActionOption(IObservableLocalizedString displayName, ButtonActions value)
        {
            DisplayName = displayName;
            Value = value;
        }

        public IObservableLocalizedString DisplayName { get; }

        public ButtonActions Value { get; }

        public override string ToString() => DisplayName.Value;

        public void Dispose() => (DisplayName as IDisposable)?.Dispose();
    }
}
