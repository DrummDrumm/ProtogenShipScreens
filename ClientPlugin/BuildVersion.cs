using System.Reflection;

[assembly: AssemblyVersion(ProtogenShipScreens.BuildVersion.Version)]
[assembly: AssemblyFileVersion(ProtogenShipScreens.BuildVersion.Version)]
[assembly: AssemblyInformationalVersion(ProtogenShipScreens.BuildVersion.Version)]

namespace ProtogenShipScreens;

// Shared by local builds and Pulsar's source compiler.
internal static class BuildVersion
{
    public const string Version = "1.0.0";
}
