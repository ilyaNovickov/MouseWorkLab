using System;
using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Core;


namespace MouseLabAvaloniaDesktop.Services.Abstractions;

public interface IMoveFinder
{
    Vector Find(IMatrix a, IMatrix b, int patchSize, int searchRange, bool fillZero = false);
}
