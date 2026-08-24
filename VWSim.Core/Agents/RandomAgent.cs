using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VWSim.Core.Models;

namespace VWSim.Core.Agents
{
    public class RandomAgent : Agent
    {
        private readonly Random _rand = new Random();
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

            return Agent.AllActions[_rand.Next(1, Agent.AllActions.Count - 1)];
        }

        public override string GetThought(VacuumPercept percept, string executedAction)
        {
            bool isDirty = percept.IsDirty;

            if (isDirty)
            {
                return "[THOUGHT] Percept: Dirt Detected! Sensor triggered. Executing SUCK...";
            }

            return $"[THOUGHT] Percept: Cell is clean. Selecting random movement from available set...: {executedAction}";
        }

        public override string GetCompletionThought(bool completedOnOwn)
        {
            return "[THOUGHT] Step limit reached. I react to dirt when seen, \nbut I wander blindly with no memory or map.";
        }
        
    }
}
