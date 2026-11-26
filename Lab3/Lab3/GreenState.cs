namespace Lab3
{
    public class GreenState : ITrafficLightState
    {
        public int Duration
        {
            get { return 25; }
        }

        public void Show(TrafficLight light)
        {
            light.Signal = "Зелений";
        }

        public void Next(TrafficLight light)
        {
            light.State = new GreenBlinkingState();
        }
    }
}
