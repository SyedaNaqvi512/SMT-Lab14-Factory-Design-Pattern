namespace FactoryDP
{
    internal class RingJewellery : IJewellery
    {
        public void Display(string details)
        {
            Console.WriteLine($"Ring selected: {details}");
        }
    }
}
