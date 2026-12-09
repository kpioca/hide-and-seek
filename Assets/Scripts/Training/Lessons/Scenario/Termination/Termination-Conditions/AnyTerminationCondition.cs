using System.Collections.Generic;
using System.Linq;
using Training.Lessons.Scenario.Termination_Conditions.Interface;

namespace Training.Lessons.Scenario.Termination_Conditions
{
    public class AnyTerminationCondition: IScenarioTerminationCondition
    {
        private readonly IEnumerable<IScenarioTerminationCondition> _conditions;

        public AnyTerminationCondition(IEnumerable<IScenarioTerminationCondition> conditions)
        {
            _conditions = conditions;
        }

        public bool IsCompleted(ScenarioContext context)
        {
            return _conditions.Any(c => c.IsCompleted(context));
        }
    }
}