using System;
using System.Collections.Generic;
using System.Text;

namespace BatchSmallifier.Model;

/// <summary>
/// pickable dimension bound. this name sucks tho
/// </summary>
/// <param name="width"></param>
/// <param name="height"></param>
public record DimensionSelection(int? width, int? height)
{
    public override string ToString()
    {
        string widthLabel = this.width?.ToString() ?? "*";
        string heightLabel = this.height?.ToString() ?? "*";
        return $"{widthLabel} x {heightLabel}";
    }
}
