using System;
using System.Collections.Generic;
using System.Text;
using MouseLabAvaloniaDesktop.Models;
using MouseLabAvaloniaDesktop.Models.Core;


namespace MouseLabAvaloniaDesktop.Providers
{
    public interface IMatrixProvider
    {
        IMatrix Create(int width, int height);
    }
}
