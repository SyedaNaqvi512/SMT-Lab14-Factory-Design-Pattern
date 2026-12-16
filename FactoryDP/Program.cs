using FactoryDP;

internal class Program
{
    private static void Main(string[] args)
    {
        // Client asks the factory for an object without using 'new' directly
        IJewellery item = JewelleryFactory.Create("ring");
        item.Display("Rose gold with a zircon stone");
        // Output: Ring selected: Rose gold with a zircon stone
    }
}
