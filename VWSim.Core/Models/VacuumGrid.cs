using System;
using System.Collections.Generic;
using System.Text;

namespace VWSim.Core.Models
{
    public class VacuumGrid
    {
        public int Rows { get; } = 0;
        public int Cols { get; } = 0;

        public VacuumGrid(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
        }

    }
}
