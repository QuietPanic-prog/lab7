namespace Module.Core;

public interface IStringCompressor
{
    string Compress(string input);
    string Decompress(string input);
}