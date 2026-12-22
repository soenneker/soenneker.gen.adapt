using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System;
using System.Buffers;

namespace Soenneker.Gen.Adapt;

internal sealed class NameCache
{
    private readonly Dictionary<ISymbol, string> _fq;
    private readonly Dictionary<ISymbol, string> _san;
    private HashSet<string>? _namespaceSink;

    public NameCache(int capacity)
    {
        _fq = new Dictionary<ISymbol, string>(capacity, SymbolEqualityComparer.Default);
        _san = new Dictionary<ISymbol, string>(capacity, SymbolEqualityComparer.Default);
    }

    public void SetNamespaceSink(HashSet<string>? sink)
    {
        _namespaceSink = sink;
    }

    public string FullyQualified(ISymbol s)
    {
        if (_fq.TryGetValue(s, out string? v)) return v;
        v = s is ITypeSymbol type ? Types.Fq(type) : s.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        _fq[s] = v;
        return v;
    }

    public string Sanitized(ISymbol s)
    {
        if (_san.TryGetValue(s, out string? v)) return v;
        return _san[s] = Sanitize(FullyQualified(s));
    }

    public string ShortName(ISymbol s)
    {
        string fq = FullyQualified(s);
        return NamespaceHelper.ToShortName(fq, _namespaceSink);
    }

    // Each row maps 32 ASCII code points to a valid identifier character.
    private const string _asciiNames =
        "________________________________" +
        "________________0123456789______" +
        "_ABCDEFGHIJKLMNOPQRSTUVWXYZ_____" +
        "_abcdefghijklmnopqrstuvwxyz_____";

    private static string Sanitize(string s)
    {
        int first = 0;
        while (first < s.Length && SanitizeChar(s[first]) == s[first])
            first++;
        if (first == s.Length)
            return s;

        char[]? rented = null;
        Span<char> buffer = s.Length <= 256 ? stackalloc char[s.Length] : (rented = ArrayPool<char>.Shared.Rent(s.Length));
        try
        {
            s.AsSpan(0, first).CopyTo(buffer);
            for (int i = first; i < s.Length; i++)
                buffer[i] = SanitizeChar(s[i]);

            return buffer.Slice(0, s.Length).ToString();
        }
        finally
        {
            if (rented != null)
                ArrayPool<char>.Shared.Return(rented);
        }
    }

    private static char SanitizeChar(char c) => c < _asciiNames.Length ? _asciiNames[c] : '_';
}
