using System;
using System.Collections.Generic;
using Module.Core;

namespace StringCompressorGUI.Services;

/// <summary>
/// Orchestrator service that manages a compressed archive of documents.
/// Relies on IStringCompressor for compression and decompression.
/// </summary>
public class ArchiveProcessor
{
    private readonly IStringCompressor _compressor;
    private readonly Dictionary<string, string> _archive = new();

    public ArchiveProcessor(IStringCompressor compressor)
    {
        _compressor = compressor ?? throw new ArgumentNullException(nameof(compressor));
    }

    /// <summary>
    /// Compresses a document and adds it to the archive.
    /// </summary>
    public void AddDocument(string name, string content)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Document name cannot be null or whitespace.", nameof(name));
        if (content == null)
            throw new ArgumentNullException(nameof(content));

        string compressed = _compressor.Compress(content);
        _archive[name] = compressed;
    }

    /// <summary>
    /// Extracts (decompresses) a document from the archive by name.
    /// </summary>
    public string ExtractDocument(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Document name cannot be null or whitespace.", nameof(name));
        if (!_archive.ContainsKey(name))
            throw new KeyNotFoundException($"Document '{name}' was not found in the archive.");

        return _compressor.Decompress(_archive[name]);
    }

    /// <summary>
    /// Removes a document from the archive.
    /// </summary>
    public void RemoveDocument(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Document name cannot be null or whitespace.", nameof(name));
        
        _archive.Remove(name);
    }

    /// <summary>
    /// Returns the average compression ratio (compressed size / original size).
    /// </summary>
    public double GetAverageCompressionRatio()
    {
        if (_archive.Count == 0) return 0.0;

        int totalOriginalLength = 0;
        int totalCompressedLength = 0;

        foreach (var kvp in _archive)
        {
            string decompressed = _compressor.Decompress(kvp.Value);
            totalOriginalLength += decompressed.Length;
            totalCompressedLength += kvp.Value.Length;
        }

        if (totalOriginalLength == 0) return 0.0;
        return (double)totalCompressedLength / totalOriginalLength;
    }

    /// <summary>
    /// Returns a map of document names to their compressed sizes.
    /// </summary>
    public Dictionary<string, int> GetDocumentStats()
    {
        var stats = new Dictionary<string, int>();
        foreach (var kvp in _archive)
        {
            stats[kvp.Key] = kvp.Value.Length;
        }
        return stats;
    }

    /// <summary>
    /// Gets the number of documents currently in the archive.
    /// </summary>
    public int DocumentCount => _archive.Count;
}
