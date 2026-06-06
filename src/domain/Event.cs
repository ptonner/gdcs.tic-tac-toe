namespace domain
{
    interface IEvent
    {
        State update(State state);
    }

    namespace event_
    {
        readonly record struct Switched : IEvent
        {
            public State update(State state)
            {
                return state with { foo = !state.foo };
            }
        }
    }
}
