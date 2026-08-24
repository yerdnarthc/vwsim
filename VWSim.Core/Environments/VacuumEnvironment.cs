using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VWSim.Core.Agents;
using VWSim.Core.Generators;
using VWSim.Core.Models;

namespace VWSim.Core.Environments
{
    public class VacuumEnvironment : Environment
    {
        private int[,] _grid;

        private List<Dirt> _dirts = new List<Dirt>();

        private int _agentX;
        private int _agentY;

        public int TotalDirtCount { get; }
        public int TotalCleanedCount { get; set; } = 0;

        public VacuumEnvironment(VacuumWorldState initialState, VacuumGrid vacuumGrid)
        {
            _grid = initialState.Grid.Clone() as int[,];

            _dirts = initialState.Dirts.Select(d => new Dirt(d.Row, d.Col, d.OffsetX, d.OffsetY)).ToList();

            // Generate a random position for the agent within the measured grid
            int[] generatedPosition = AgentPositionGenerator.GeneratePosition(vacuumGrid);

            _agentX = generatedPosition[0];
            _agentY = generatedPosition[1];

            TotalDirtCount = _dirts.Count;
        }

        public int[,] Grid => _grid;
        
        public List<Dirt> Dirts => _dirts;

        public bool IsDirty(int x, int y)
        {
            return _grid[x, y] == 1;
        }

        public bool IsAllCleaned()
        {
            return _dirts.Count == 0;
        }

        private void CleanCell(int x, int y)
        {
            _grid[x, y] = 0; // Mark the cell as clean

            // Remove the corresponding dirt object from the list
            _dirts.RemoveAll(d => d.Row == x && d.Col == y);

            TotalCleanedCount++;
        }

        public int[] AgentLoc()
        {
            return new int[] { _agentX, _agentY };
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Vacuum Environment Grid State:");

            for (int row = 0; row < _grid.GetLength(0); row++)
            {
                for (int col = 0; col < _grid.GetLength(1); col++)
                {
                    sb.Append(_grid[row, col] + " ");
                }
                sb.AppendLine();
            }

            sb.AppendLine();

            sb.AppendLine($"Agent Position: ({_agentX}, {_agentY})");
            
            return sb.ToString();
        }

        public override void ExecuteAction(Agent agent, string action)
        {
            // Implementation for executing actions in the vacuum environment
            string act = action as string;

            if (act == null)
            {
                agent.Performance -= 1; // Penalize for invalid action
                return;
            }

            if (act.Equals("Suck"))
            {
                if (IsDirty(_agentX, _agentY))
                {
                    agent.Performance += 10; // Reward for cleaning
                    CleanCell(_agentX, _agentY);
                }
            }
            else if (act.Equals("MoveUp") && _agentX > 0)
            {
                _agentX--;
                agent.Performance -= 1; // Cost for moving
            }
            else if (act.Equals("MoveDown") && _agentX < _grid.GetLength(0) - 1)
            {
                _agentX++;
                agent.Performance -= 1; // Cost for moving
            }
            else if (act.Equals("MoveLeft") && _agentY > 0)
            {
                _agentY--;
                agent.Performance -= 1; // Cost for moving
            }
            else if (act.Equals("MoveRight") && _agentY < _grid.GetLength(1) - 1)
            {
                _agentY++;
                agent.Performance -= 1; // Cost for moving
            }
            else if (act.Equals("NoOp"))
            {
                // No operation, no change in performance
            }
            else
            {
                agent.Performance -= 1; // Penalize for invalid action
            }
        }

        public override VacuumPercept Percept(Agent agent)
        {
            return new VacuumPercept(
                _agentX,
                _agentY,
                _grid[_agentX, _agentY] == 1,
                _agentX == 0,
                _agentX == _grid.GetLength(0) - 1,
                _agentY == 0,
                _agentY == _grid.GetLength(1) - 1);
        }
    }
}
