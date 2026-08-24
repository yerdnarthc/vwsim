using System;
using System.Collections.Generic;
using System.Text;
using VWSim.Core.Models;

namespace VWSim.Core.Generators
{
    public class VacuumWorldGenerator
    {
        private readonly Random _rand;

        public VacuumWorldGenerator()
        {
            _rand = new Random();
        }

        public VacuumWorldState Generate(VacuumGrid vacuumGrid)
        {
            int[,] grid = new int[vacuumGrid.Rows, vacuumGrid.Cols];
            List<Dirt> dirts = new List<Dirt>();

            // Generate grid with random dirt positions
            for (int row = 0; row < vacuumGrid.Rows; row++)
            {
                for (int col = 0; col < vacuumGrid.Cols; col++)
                {
                    grid[row, col] = _rand.Next(0, 2); // 0 for clean, 1 for dirty
                }
            }

            // Generate Dirt objects
            int dirtRandomOffset = 5;

            for (int row = 0; row < vacuumGrid.Rows; row++)
            {
                for (int col = 0; col < vacuumGrid.Cols; col++)
                {
                    int offsetX = _rand.Next(-dirtRandomOffset, dirtRandomOffset + 1);
                    int offsetY = _rand.Next(-dirtRandomOffset, dirtRandomOffset + 1);

                    if (grid[row, col] == 1)
                    {
                        dirts.Add(new Dirt(row, col, offsetX, offsetY));
                    }
                }
            }

            return new VacuumWorldState(
                grid, 
                dirts
            );
        }

    }
}
