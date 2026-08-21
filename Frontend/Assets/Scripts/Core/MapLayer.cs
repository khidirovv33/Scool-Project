using System;

namespace ThreeDEducation.Core
{
    /// <summary>Слои карты, переключаемые в Layer Panel (раздел 17 ТЗ).</summary>
    [Flags]
    public enum MapLayer
    {
        None = 0,
        Countries = 1 << 0,
        Borders = 1 << 1,
        Cities = 1 << 2,
        Capitals = 1 << 3,
        Mountains = 1 << 4,
        Rivers = 1 << 5,
        Lakes = 1 << 6,
        Oceans = 1 << 7,
        Seas = 1 << 8
    }
}
