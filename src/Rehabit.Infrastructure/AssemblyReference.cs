using System.Reflection;

namespace Rehabit.Infrastructure;

/// <summary>Marker used to locate the Infrastructure assembly (e.g. in architecture tests).</summary>
public static class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
