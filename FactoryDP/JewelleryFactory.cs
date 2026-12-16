namespace FactoryDP
{
    internal class JewelleryFactory
    {
        public static IJewellery Create(string type)
        {
            return type.ToLower() switch
            {
                "ring" => new RingJewellery(),
                "necklace" => new NecklaceJewellery(),
                _ => throw new ArgumentException($"Unsupported type: {type}")
            };
        }
    }
}
