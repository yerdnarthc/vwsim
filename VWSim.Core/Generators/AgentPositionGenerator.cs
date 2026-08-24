using System;
using System.Collections.Generic;
using System.Text;
using VWSim.Core.Models;

namespace VWSim.Core.Generators
{
    public static class AgentPositionGenerator
    {
        private static Random _random = new Random();

        public static int[] GeneratePosition(VacuumGrid vacuumGrid)
        {
            int x = _random.Next(0, vacuumGrid.Rows);
            int y = _random.Next(0, vacuumGrid.Cols);

            return new int[] { x, y };
        }
    }
}
