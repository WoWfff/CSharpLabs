using System;

namespace Lab3
{
    public class TrafficLight
    {
        private ITrafficLightState state;
        private int elapsed;

        public TrafficLight() : this(new RedState()) { }

        public TrafficLight(ITrafficLightState state)
        {
            State = state;
        }

        public string Signal { get; set; }

        public int Elapsed
        {
            get { return elapsed; }
        }

        public ITrafficLightState State
        {
            get { return state; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(State));
                state = value;
                elapsed = 0;
                state.Show(this);
            }
        }

        public void Switch()
        {
            state.Next(this);
        }

        public void Tick(int seconds)
        {
            if (seconds < 0)
                throw new ArgumentOutOfRangeException(nameof(seconds), "Час не може бути від'ємним");
            int total = elapsed + seconds;
            while (total >= state.Duration)
            {
                total -= state.Duration;
                Switch();
            }
            elapsed = total;
        }

        public override string ToString()
        {
            return $"{Signal} ({elapsed} з {state.Duration} с)";
        }
    }
}
