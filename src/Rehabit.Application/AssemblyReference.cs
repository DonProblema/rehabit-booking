using System.Reflection;

namespace Rehabit.Application;

/// <summary>Marker used to locate the Application assembly (e.g. for handler and validator scanning).</summary>
public static class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
