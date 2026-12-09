using System.Reflection;

namespace Rehabit.Domain;

/// <summary>Marker used to locate the Domain assembly (e.g. in architecture tests).</summary>
public static class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
