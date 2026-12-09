namespace Agents.Actions.Enum
{
    public class ActionSeekerDiscrete
    {
        public enum ID
        {
            Grab,
            Ability
        }

        public class Grab
        {
            public enum ID
            {
                None,
                StartDrag,
                EndDrag
            }
        }

        public class Ability
        {
            public enum ID
            {
                None,
                StartDisassembly,
                EndDisassembly,
            }
        }
    }
}