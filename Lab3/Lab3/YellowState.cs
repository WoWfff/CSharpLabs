namespace Lab3
{
    public class YellowState : ITrafficLightState
    {
        public int Duration
        {
            get { return 3; }
        }

        public void Show(TrafficLight light)
        {
            light.Signal = "Жовтий";
        }

        public void Next(TrafficLight light)
        {
            light.State = new RedState();
        }
    }
}
