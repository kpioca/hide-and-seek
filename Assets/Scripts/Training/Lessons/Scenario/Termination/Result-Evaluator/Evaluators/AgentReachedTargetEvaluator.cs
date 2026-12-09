using System;
using Training.Lessons.Scenario.Termination.Interface;

namespace Training.Lessons.Scenario.Result_Evaluator
{
    public class AgentReachedTargetEvaluator: IScenarioResultEvaluator
    {
        private readonly Guid _agentId;

        public AgentReachedTargetEvaluator(Guid agentId)
        {
            _agentId = agentId;
        }

        public ScenarioResult Evaluate(ScenarioContext context)
        {
            foreach (var agent in context.Agents)
            {
                if (agent.ID == _agentId)
                    return agent.IsTargetReached
                        ? ScenarioResult.Success(null,$"[{_agentId}] Agent Reached Target")
                        : ScenarioResult.Failure(null,$"[{_agentId}] Agent did not reach Target");
            }
            
            return ScenarioResult.Failure(null,$"[{_agentId}] Agent not found");
        }
    }
}