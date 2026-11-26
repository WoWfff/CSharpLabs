namespace Lab3
{
    public class RedYellowState : ITrafficLightState
    {
        public int Duration
        {
            get { return 2; }
        }

        public void Show(TrafficLight light)
        {
            light.Signal = "Червоний та жовтий";
        }

        public void Next(TrafficLight light)
        {
            light.State = new GreenState();
        }
    }
}
