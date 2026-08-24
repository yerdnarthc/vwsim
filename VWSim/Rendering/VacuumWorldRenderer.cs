using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using VWSim.Core.Environments;
using VWSim.Core.Models;

namespace VWSim.Rendering
{
    public class VacuumWorldRenderer
    {
        private readonly int _pictureBoxSize;
        private readonly int _cellSize;
        private readonly int _gridSize;

        public VacuumWorldRenderer(int pictureBoxSize, int cellSize, int gridSize)
        {
            _pictureBoxSize = pictureBoxSize;
            _cellSize = cellSize;
            _gridSize = gridSize;
        }

        public Bitmap Render(VacuumEnvironment env)
        {
            Bitmap bitmap = new Bitmap(_pictureBoxSize, _pictureBoxSize);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                DrawGrid(g);
                DrawAgent(env, g);
                DrawDirt(env, g);
            }

            return bitmap;
        }

        private void DrawGrid(Graphics g)
        {
            g.Clear(Color.Black);

            float constGrid = 2;
            float constPenWidth = 1;
            float constPenWidthRate = 0.25F;

            float penWidth = constPenWidth - ((_gridSize - constGrid) * constPenWidthRate);

            using (Pen gridPen = new Pen(Color.White, penWidth))
            {
                // Draw horizontal line dividing top and bottom rows
                for (int row = 2, i = 1; row <= _gridSize; row++, i++)
                {
                    g.DrawLine(gridPen, 0, _cellSize * i, _pictureBoxSize, _cellSize * i);
                }

                // Draw vertical line dividing left and right columns
                for (int col = 2, j = 1; col <= _gridSize; col++, j++)
                {
                    g.DrawLine(gridPen, _cellSize * j, 0, _cellSize * j, _pictureBoxSize);
                }
            }
        }

        private void DrawAgent(VacuumEnvironment env, Graphics g)
        {
            int[] agentLoc = env.AgentLoc();

            int agentY = agentLoc[0];
            int agentX = agentLoc[1];

            float constGrid = 2;
            float constRad = 20;
            float constRadRate = 3.5F;

            /*
             * Adjust the offset multiplier to control how far the agent is from the top-left corner of the cell.
             * Positive offsetX = move right, Negative offsetX = move left
             * Positive offsetY = move down, Negative offsetY = move up
             */

            float constOffsetMultiplier = 14;
            float constOffsetRate = 2;

            float offsetXMultiplier = constOffsetMultiplier - ((_gridSize - constGrid) * constOffsetRate);
            float offsetYMultiplier = constOffsetMultiplier - ((_gridSize - constGrid) * constOffsetRate);

            float centerX = (agentX * _cellSize) + (_cellSize / 2) - offsetXMultiplier;
            float centerY = (agentY * _cellSize) + (_cellSize / 2) - offsetYMultiplier;

            float radius = constRad - ((_gridSize - constGrid) * constRadRate);

            using (Brush agentBrush = new SolidBrush(Color.Red))
            {
                g.FillEllipse(agentBrush, 
                              centerX - radius, 
                              centerY - radius, 
                              radius * 2, 
                              radius * 2);
            }
        }

        private void DrawDirt(VacuumEnvironment env, Graphics g)
        {
            int rows = env.Grid.GetLength(0);
            int cols = env.Grid.GetLength(1);

            Brush dirtBrush = new SolidBrush(Color.Sienna);

            float constGrid = 2;
            float constDirtSize = 8;
            float constDirtSizeRate = 1.5F;

            float dirtWidth = constDirtSize - ((_gridSize - constGrid) * constDirtSizeRate);
            float dirtHeight = constDirtSize - ((_gridSize - constGrid) * constDirtSizeRate);

            float constOffset = 15;
            float constOffsetRate = 1.75F;

            // Adjust this value to control the distance of dirt from the center of the cell
            float dirtOffsetX = constOffset - ((_gridSize - constGrid) * constOffsetRate);

            // Adjust this value to control the distance of dirt from the center of the cell
            float dirtOffsetY = constOffset - ((_gridSize - constGrid) * constOffsetRate); 

            List<Dirt> dirts = env.Dirts;

            foreach (Dirt dirt in dirts)
            {
                float centerX = (dirt.Col * _cellSize) + (_cellSize / 2) + dirt.OffsetX + dirtOffsetX;
                float centerY = (dirt.Row * _cellSize) + (_cellSize / 2) + dirt.OffsetY + dirtOffsetY;

                g.FillEllipse(dirtBrush,
                              centerX - dirtWidth / 2,
                              centerY - dirtHeight / 2,
                              dirtWidth,
                              dirtHeight);
            }

            dirtBrush.Dispose();
        }

    }
}
