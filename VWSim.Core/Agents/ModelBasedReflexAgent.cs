using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VWSim.Core.Models;

namespace VWSim.Core.Agents
{
    public class ModelBasedReflexAgent : Agent
    {
        private (int x, int y) _currentPos = (0, 0);

        private string _lastAction = null;

        // Memory of this model-based reflex agent
        private readonly Dictionary<(int x, int y), bool> _worldModel = new Dictionary<(int x, int y), bool>();

        // Boundaries coordinate that the agent discovers through movement attempts
        private int? _minX, _maxX, _minY, _maxY;

        public override object Program(VacuumPercept percept)
        {
            int sensedX = percept.Row;
            int sensedY = percept.Col;
            bool isDirty = percept.IsDirty;

            // Only record a boundary hit if the last action was a movement that failed to change coordinates
            bool isMoveAction = _lastAction != AgentAction.Suck && _lastAction != AgentAction.NoOp;

            // Record if a move failed (either agent hit a boundary/wall)
            if (_lastAction != null && isMoveAction && (sensedX, sensedY) == _currentPos)
            {
                RecordBoundaryHit(_lastAction, _currentPos);
            }

            _currentPos = (sensedX, sensedY);

            _worldModel[_currentPos] = isDirty;

            if (IsEnvironmentFullyExploredAndClean())
            {
                this.AmIDoneCleaningAllDirtyCells = true;
                return AgentAction.NoOp;
            }

            if (isDirty)
            {
                _lastAction = AgentAction.Suck;
                return AgentAction.Suck;
            }

            _lastAction = ChooseNextExplorationMove();

            return _lastAction;
        }

        private void RecordBoundaryHit(string action, (int x, int y) pos)
        {
            // Infer grid boundary relative to the current coordinates
            switch (action)
            {
                case AgentAction.MoveLeft: _minY = pos.y; break;
                case AgentAction.MoveRight: _maxY = pos.y; break;
                case AgentAction.MoveUp: _minX = pos.x; break;
                case AgentAction.MoveDown: _maxX = pos.x; break;
            }
        }

        private bool IsEnvironmentFullyExploredAndClean()
        {
            // Can't be done if agent still have memory of dirty cells
            if (_worldModel.Values.Any(isDirty => isDirty))
            {
                return false;
            }

            // Can't be done if agent haven't mapped all 4 boundaries yet
            if (!_minX.HasValue || !_maxX.HasValue || !_minY.HasValue || !_maxY.HasValue)
            {
                return false;
            }

            // Calculate total expected grid volume from discovered bounds
            int expectedTotalCells = (_maxX.Value - _minX.Value + 1) * (_maxY.Value - _minY.Value + 1);
            
            // Truly done when visited cells match discovered grid volume AND all are clean
            return _worldModel.Count == expectedTotalCells;
        }

        private string ChooseNextExplorationMove()
        {
            string[] moves =
            {
                AgentAction.MoveRight,
                AgentAction.MoveDown,
                AgentAction.MoveLeft,
                AgentAction.MoveUp
            };

            foreach (string move in moves)
            {
                (int x, int y) nextPosition = GetNextPosition(_currentPos, move);

                if (CanMoveFrom(_currentPos, move) && !_worldModel.ContainsKey(nextPosition))
                    return move;
            }

            Queue<((int x, int y) position, string firstMove)> positionsToVisit =
                new Queue<((int x, int y), string)>();
            HashSet<(int x, int y)> visitedPositions =
                new HashSet<(int x, int y)> { _currentPos };

            foreach (string move in moves)
            {
                if (!CanMoveFrom(_currentPos, move))
                    continue;

                (int x, int y) nextPosition = GetNextPosition(_currentPos, move);
                positionsToVisit.Enqueue((nextPosition, move));
                visitedPositions.Add(nextPosition);
            }

            while (positionsToVisit.Count > 0)
            {
                ((int x, int y) position, string firstMove) = positionsToVisit.Dequeue();

                if (!_worldModel.ContainsKey(position))
                    return firstMove;

                foreach (string move in moves)
                {
                    if (!CanMoveFrom(position, move))
                        continue;

                    (int x, int y) nextPosition = GetNextPosition(position, move);

                    if (visitedPositions.Add(nextPosition))
                        positionsToVisit.Enqueue((nextPosition, firstMove));
                }
            }

            return AgentAction.NoOp;
        }

        private bool CanMoveFrom((int x, int y) position, string action)
        {
            switch (action)
            {
                case AgentAction.MoveRight: return !_maxY.HasValue || position.y < _maxY.Value;
                case AgentAction.MoveLeft: return !_minY.HasValue || position.y > _minY.Value;
                case AgentAction.MoveDown: return !_maxX.HasValue || position.x < _maxX.Value;
                case AgentAction.MoveUp: return !_minX.HasValue || position.x > _minX.Value;
                default: return false;
            }
        }

        private (int x, int y) GetNextPosition((int x, int y) position, string action)
        {
            switch (action)
            {
                case AgentAction.MoveRight: return (position.x, position.y + 1);
                case AgentAction.MoveLeft: return (position.x, position.y - 1);
                case AgentAction.MoveDown: return (position.x + 1, position.y);
                case AgentAction.MoveUp: return (position.x - 1, position.y);
                default: return position;
            }
        }

        public override string GetThought(VacuumPercept percept, string executedAction)
        {
            bool isDirty = percept.IsDirty;

            if (executedAction == AgentAction.NoOp)
            {
                return "[THOUGHT] Memory verified: All cells explored. \n0 dirty cells remaining.";
            }

            if (isDirty) 
            {
                return "[THOUGHT] Percept: Dirt Detected! Recording position to memory and cleaning...";
            }

            return $"[THOUGHT] Analyzing memory map... Navigating to unexplored cell...: {executedAction}";
        }

        public override string GetCompletionThought(bool completedOnOwn)
        {
            if (completedOnOwn)
            {
                return "[THOUGHT] Memory verified: All cells explored & clean. \nMy job is done here!";
            }

            return "[THOUGHT] Step limit reached before full map verification was completed.";
        }

        public override string GetFinalReport(int dirtsCleaned, int totalEnvironmenmtDirts)
        {
            string status = this.AmIDoneCleaningAllDirtyCells ? "TRUE (Verified by Map)" : "FALSE (Exploration Incomplete)";
            string totalDirtsInfo = this.AmIDoneCleaningAllDirtyCells ? totalEnvironmenmtDirts.ToString() : "?";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Agent Able To Clean All Dirty Cells: \n{status}");
            sb.AppendLine($"\nDirts Cleaned: {dirtsCleaned} / {totalDirtsInfo}");

            return sb.ToString();
        }

    }
}
