namespace Lab3
{
    public interface ITrafficLightState
    {
        int Duration { get; }
        void Show(TrafficLight light);
        void Next(TrafficLight light);
    }
}
