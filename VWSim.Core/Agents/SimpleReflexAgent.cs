using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VWSim.Core.Models;

namespace VWSim.Core.Agents
{
    public class SimpleReflexAgent : Agent
    {
        public override object Program(VacuumPercept percept)
        {
            if (percept == null)
            {
                return null;
            }

            bool isDirty = percept.IsDirty;

            if (isDirty)
            {
                return AgentAction.Suck;
            }

            bool canMoveUp = !percept.UpBlocked;
            bool canMoveDown = !percept.DownBlocked;
            bool canMoveLeft = !percept.LeftBlocked;
            bool canMoveRight = !percept.RightBlocked;

            if (canMoveUp && canMoveRight)
            {
                return AgentAction.MoveUp;
            }
            else if (canMoveDown && canMoveRight)
            {
                return AgentAction.MoveRight;   
            }
            else if (canMoveDown && canMoveLeft)
            {
                return AgentAction.MoveDown;
            }
            else if (canMoveUp && canMoveLeft)
            {
                return AgentAction.MoveLeft;
            }
            else if (canMoveUp)
            {
                return AgentAction.MoveUp;
            }
            else if (canMoveDown)
            {
                return AgentAction.MoveDown;
            }
            else if (canMoveLeft)
            {
                return AgentAction.MoveLeft;
            }
            else if (canMoveRight)
            {
                return AgentAction.MoveRight;
            }

            return null;

        }

        public override string GetThought(VacuumPercept percept, string executedAction)
        {
            bool isDirty = percept.IsDirty;

            if (isDirty) 
            {
                return "[THOUGHT] Percept: Dirt Detected! Sensor triggered. Executing SUCK...";
            }

            return $"[THOUGHT] Percept: Cell is clean. Standard rule triggered: Move to adjacent square...: {executedAction}";
        }

        public override string GetCompletionThought(bool completedOnOwn)
        {
            return "[THOUGHT] Step limit reached. \nI cannot retain history or know if dirt exists elsewhere.";
        }

    }
}
