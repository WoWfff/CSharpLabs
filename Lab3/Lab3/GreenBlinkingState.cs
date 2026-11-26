namespace Lab3
{
    public class GreenBlinkingState : ITrafficLightState
    {
        public int Duration
        {
            get { return 3; }
        }

        public void Show(TrafficLight light)
        {
            light.Signal = "Зелений блимаючий";
        }

        public void Next(TrafficLight light)
        {
            light.State = new YellowState();
        }
    }
}
