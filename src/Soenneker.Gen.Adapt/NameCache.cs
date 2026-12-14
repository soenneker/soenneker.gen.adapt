using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Text;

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

    private static string Sanitize(string s)
    {
        var sb = new StringBuilder(s.Length);
        for (var i = 0; i < s.Length; i++)
        {
            char ch = s[i];
            if (ch is >= 'a' and <= 'z' ||
                ch is >= 'A' and <= 'Z' ||
                ch is >= '0' and <= '9')
            {
                sb.Append(ch);
            }
            else
            {
                sb.Append('_');
            }
        }
        return sb.ToString();
    }
}
