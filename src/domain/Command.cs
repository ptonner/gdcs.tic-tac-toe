using System.Collections.Generic;

namespace domain
{
    interface ICommand
    {
        List<domain.IEvent> decide(State state);
    }

    namespace command
    {
        readonly record struct Switch : ICommand
        {
            List<IEvent> ICommand.decide(State state)
            {
                return [new domain.event_.Switched()];
            }
        }
    }
}
