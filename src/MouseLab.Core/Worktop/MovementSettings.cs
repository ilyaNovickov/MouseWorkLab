using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using MouseLabAvaloniaDesktop.Models.DTO;

namespace MouseLabAvaloniaDesktop.Models.Worktop
{
    public sealed class MovementProperties : ObservableObject, IDataTransferObject<MovementPropertiesDto>
    {
        public const double DefaultInitialSpeed = 10d;
        public const double DefaultAcceleration = 0d;
        public const int DefaultDelayMs = 0;
        public const int DefaultWheelBeforeMovement = 0;
        public const int MaxActions = 512;
        public const bool DefaultIsRaised = false;

        private double _initialSpeed = DefaultInitialSpeed;
        private double _acceleration = DefaultAcceleration;
        private int _delayMs = DefaultDelayMs;
        private int _wheelBeforeMovement = DefaultWheelBeforeMovement;
        private bool _isRaised = DefaultIsRaised;
        private readonly List<ButtonEventAction> _actions = new();
        private bool _hasInitialSpeedError;
        private bool _hasAccelerationError;
        private bool _hasDelayMsError;

        public double InitialSpeed
        {
            get => _initialSpeed;
            private set => SetProperty(ref _initialSpeed, value);
        }

        public double Acceleration
        {
            get => _acceleration;
            private set => SetProperty(ref _acceleration, value);
        }

        public int DelayMs
        {
            get => _delayMs;
            private set => SetProperty(ref _delayMs, value);
        }

        public int WheelBeforeMovement
        {
            get => _wheelBeforeMovement;
            set => SetProperty(ref _wheelBeforeMovement, value);
        }

        public bool IsRaised
        {
            get => _isRaised;
            set => SetProperty(ref _isRaised, value);
        }

        public IReadOnlyList<ButtonEventAction> Actions => _actions;

        public bool HasInitialSpeedError => _hasInitialSpeedError;

        public bool HasAccelerationError => _hasAccelerationError;

        public bool HasDelayMsError => _hasDelayMsError;

        public bool IsValid => !_hasInitialSpeedError && !_hasAccelerationError && !_hasDelayMsError;

        public static bool IsValidInitialSpeed(double value) => double.IsFinite(value) && value >= 0d;

        public static bool IsValidAcceleration(double value) => double.IsFinite(value) && value >= 0d;

        public static bool IsValidDelayMs(int value) => value >= 0;

        public bool TrySetInitialSpeed(double value) =>
            TrySet(value, IsValidInitialSpeed, ref _hasInitialSpeedError,
                   nameof(HasInitialSpeedError), x => InitialSpeed = x);

        public bool TrySetAcceleration(double value) =>
            TrySet(value, IsValidAcceleration, ref _hasAccelerationError,
                   nameof(HasAccelerationError), x => Acceleration = x);

        public bool TrySetDelayMs(int value) =>
            TrySet(value, IsValidDelayMs, ref _hasDelayMsError,
                   nameof(HasDelayMsError), x => DelayMs = x);

        public MovementPropertiesDto ToDto() => new()
        {
            InitialSpeed = InitialSpeed,
            Acceleration = Acceleration,
            DelayMs = DelayMs,
            WheelBeforeMovement = WheelBeforeMovement,
            IsRaised = IsRaised,
            Actions = _actions.Select(action => action.ToDto()).ToList()
        };

        public void LoadDto(MovementPropertiesDto value)
        {
            TrySetInitialSpeed(value.InitialSpeed);
            TrySetAcceleration(value.Acceleration);
            TrySetDelayMs(value.DelayMs);
            WheelBeforeMovement = value.WheelBeforeMovement;
            IsRaised = value.IsRaised;

            ClearActions();
            if (value.Actions is null)
                return;

            foreach (ButtonEventActionDto saved in value.Actions.Take(MaxActions))
            {
                var action = new ButtonEventAction();
                action.LoadDto(saved);
                AddAction(action);
            }
        }

        public bool AddAction(ButtonEventAction action)
        {
            if (_actions.Count >= MaxActions)
                return false;

            _actions.Add(action);
            OnPropertyChanged(nameof(Actions));
            return true;
        }

        public bool RemoveAction(ButtonEventAction action)
        {
            bool removed = _actions.Remove(action);
            if (removed)
                OnPropertyChanged(nameof(Actions));

            return removed;
        }

        public void ClearActions()
        {
            if (_actions.Count == 0)
                return;

            _actions.Clear();
            OnPropertyChanged(nameof(Actions));
        }

        public double GetTotalActionsTimeMs()
        {
            double total = 0d;
            foreach (ButtonEventAction action in _actions)
                total += action.TimeMs;

            return total;
        }

        private bool TrySet<T>(T value, Func<T, bool> isValid, ref bool hasError,
                               string errorProperty, Action<T> assign)
        {
            if (!isValid(value))
            {
                SetError(ref hasError, errorProperty, true);
                return false;
            }

            assign(value);
            SetError(ref hasError, errorProperty, false);
            return true;
        }

        private void SetError(ref bool field, string propertyName, bool value)
        {
            if (field == value)
                return;

            field = value;
            OnPropertyChanged(propertyName);
            OnPropertyChanged(nameof(IsValid));
        }
    }
}
