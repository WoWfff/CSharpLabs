namespace Lab3
{
    public class RedState : ITrafficLightState
    {
        public int Duration
        {
            get { return 30; }
        }

        public void Show(TrafficLight light)
        {
            light.Signal = "Червоний";
        }

        public void Next(TrafficLight light)
        {
            light.State = new RedYellowState();
        }
    }
}
