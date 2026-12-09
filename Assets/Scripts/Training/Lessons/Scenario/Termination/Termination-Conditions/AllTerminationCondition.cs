using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Training.Lessons.Scenario.Termination_Conditions.Interface;

namespace Training.Lessons.Scenario.Termination_Conditions
{
    public class AllTerminationCondition: IScenarioTerminationCondition
    {
        private readonly IEnumerable<IScenarioTerminationCondition> _conditions;

        public AllTerminationCondition(IEnumerable<IScenarioTerminationCondition> conditions)
        {
            _conditions = conditions;
        }

        public bool IsCompleted(ScenarioContext context)
        {
            return _conditions.All(c => c.IsCompleted(context));
        }
    }
}