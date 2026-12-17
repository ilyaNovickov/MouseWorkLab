using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Settings;
using MouseLabAvaloniaDesktop.Models.Mouse;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using MouseLabAvaloniaDesktop.Models.Matrixes;
using MouseLabAvaloniaDesktop.Models.Core;

namespace MouseLabAvaloniaDesktop.Services.Implementations
{
    public class ModelingEnv
    {
        private readonly IMatrixRandomizer _matrixRandomizer;
        private Matrix _worktop;

        public ModelingEnv(IMatrixRandomizer matrixRandomizer)
        {
            _worktop = new Matrix(ModelingSettings.DefaultWorktopResolution, ModelingSettings.DefaultWorktopResolution);
            _matrixRandomizer = matrixRandomizer;
        }

        public IReadOnlyMatrix Worktop { get => _worktop; }

        public WorktopModel WorktopModel { get; } = new();

        public VirtualMouse Mouse { get; } = new();

        public event EventHandler? WorktopModelChanged;

        public int? Seed { get; private set; }

        public void GenerateNewWorktop(int resolution, int? requestedSeed = null)
        {
            Seed = requestedSeed ?? Random.Shared.Next();

            if (_worktop.Width != resolution)
            {
                var old = _worktop;
                _worktop = new Matrix(resolution, resolution);
                old.Dispose();
            }

            _matrixRandomizer.Randomize(_worktop.SpanBytes, Seed.Value);
        }

        public void RaiseWorktopModelChanged() =>
            WorktopModelChanged?.Invoke(this, EventArgs.Empty);


    }
}
