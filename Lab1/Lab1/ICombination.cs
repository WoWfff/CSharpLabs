namespace Lab1
{
    public interface ICombination
    {
        int N { get; set; }
        int M { get; set; }

        long Count();

        int CompareTo(Combination other);
    }
}
