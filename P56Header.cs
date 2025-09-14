using System;
using System.Runtime.InteropServices;

namespace SCIDumper.SCI32.SCIHeaders
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct P56Header
    {
        public Int32 PictureType;        // 0x00008181
        public Int16 CellTableOffset;    // usually 14
        public Byte NumCells;           // 1
        public Byte IsCompressed;       // 0
        public Int16 CellRecordSize;     // 0x2A
        public Int32 PaletteOffset;      // usually 62
        public Int16 Width;
        public Int16 Height;

        public static P56Header Create(Int16 width, Int16 height)
        {
            return new P56Header
            {
                PictureType = 0x00008181,
                CellTableOffset = 14,
                NumCells = 1,
                IsCompressed = 0,
                CellRecordSize = 0x2A,
                PaletteOffset = 62,
                Width = width,
                Height = height
            };
        }
    }
}
