namespace FactoryDP
{
    internal class NecklaceJewellery : IJewellery
    {
        public void Display(string details)
        {
            Console.WriteLine($"Necklace selected: {details}");
        }
    }
}
