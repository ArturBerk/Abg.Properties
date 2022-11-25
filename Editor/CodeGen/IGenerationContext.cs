namespace Abg.Properties
{
    internal interface IGenerationContext
    {
        string GenerationNamespace { get; }
        bool IsBagsPublic { get; }
        bool MarkWithPreserveAttribute { get; }
        bool SetBagInstance { get; }
        string FilenameFormat { get; }
    }
}