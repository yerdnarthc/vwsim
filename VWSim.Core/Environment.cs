using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VWSim.Core
{
    public abstract class Environment
    {
        public abstract void ExecuteAction(Agent agent, string action);
        public abstract VacuumPercept Percept(Agent agent);
    }
}
