namespace Soenneker.Gen.Adapt.Tests;

// These tests exercise the reflection implementation independently of generated call-site mappings.
internal static class ReflectionMap<TDestination>
{
    internal static readonly System.Func<object, TDestination> Invoke = GenAdapt.AdaptViaReflection<TDestination>;
}
