using System.Reflection;
using MelonLoader;
using QOLMod;
using SR2E.Expansion;

// PLEASE COPY THIS FILE INTO YOUR PROJECT AS IS!
// I WILL NOT - Az

// Leave this as is
[assembly: AssemblyTitle(BuildInfo.Name)]
[assembly: AssemblyDescription(BuildInfo.Description)]
[assembly: AssemblyCompany(BuildInfo.Company)]
[assembly: AssemblyProduct(BuildInfo.Name)]
[assembly: AssemblyCopyright($"Created by {BuildInfo.Author}")]
[assembly: AssemblyTrademark(BuildInfo.Company)]
[assembly: AssemblyVersion(BuildInfo.Version)]
[assembly: AssemblyFileVersion(BuildInfo.Version)]

[assembly: MelonInfo(typeof(MLEntrypoint), BuildInfo.Name, BuildInfo.Version, BuildInfo.Author, BuildInfo.DownloadLink)]
[assembly: MelonGame("MonomiPark", "SlimeRancher2")]

[assembly: AssemblyMetadata(SR2EExpansionAttributes.CoAuthors, BuildInfo.CoAuthors)]
[assembly: AssemblyMetadata(SR2EExpansionAttributes.DisplayVersion, BuildInfo.DisplayVersion)]
[assembly: AssemblyMetadata(SR2EExpansionAttributes.MinSR2EVersion, BuildInfo.MinSr2EVersion)]
[assembly: AssemblyMetadata(SR2EExpansionAttributes.Discord, BuildInfo.Discord)]
[assembly: AssemblyMetadata(SR2EExpansionAttributes.Contributors, BuildInfo.Contributors)]
[assembly: AssemblyMetadata(SR2EExpansionAttributes.SourceCode, BuildInfo.SourceCode)]
[assembly: AssemblyMetadata(SR2EExpansionAttributes.Nexus, BuildInfo.Nexus)]
[assembly: AssemblyMetadata(SR2EExpansionAttributes.UsePrism, BuildInfo.UsePrism)]
[assembly: AssemblyMetadata(SR2EExpansionAttributes.IsExpansion, "true")]

[assembly: MelonAdditionalDependencies("SR2E")]

// Modifies the minimum ML version required (mandatory)
[assembly: VerifyLoaderVersion(0, 7, 3, true)]
// Sets a color of your melon (mandatory)
[assembly: MelonColor(255, 77, 149, 203)]

#pragma warning disable RCS1110 // Declare type inside namespace

//Set your main class inside the typeof argument, it has to be an SR2EExpansion
// ReSharper disable once CheckNamespace
internal static class GetEntrypointType
{
    // ReSharper disable once InconsistentNaming
    public static Type type => typeof(QOLEntryPoint);
}

internal static class BuildInfo
{
    internal const string Name = "Slime Rancher 2 QOL";
    internal const string Description = "Adds quality of life features to the game";
    internal const string Author = "PinkTarr";
    internal const string CoAuthors = "";
    internal const string Contributors = "AlchlcSystm";
    internal const string Company = "";
    //Version is shown my ML
    //DisplayVersion is shown by SR2E
    //DisplayVersion automatically gets a -dev at the end if SR2MP is compiled by GitHub Action
    internal const string Version = "0.0.0";
    internal const string DisplayVersion = "0.0.0-dev"; // Auto-Dev_Do_not_remove
    internal const string DownloadLink = "";
    internal const string SourceCode = "https://github.com/TheanMcGarity/SR2QualityOfLifeMod";
    internal const string Nexus = "";
    internal const string UsePrism = "false";
    internal const string Discord = "https://discord.com/invite/a7wfBw5feU"; // Discord Link for th Expansion.  (optional, set as null if none)
    internal const string MinSr2EVersion = SR2E.BuildInfo.CodeVersion; // e.g "3.4.3", the min required SR2 version. No beta or alpha versions
    internal const string RequiredGameVersion = "1.2.0"; //e.g 1.1.0 or something similar (optional)
    internal const string ExactRequiredGameVersion = "1.2.0"; //e.g 1.1.0 or something similar (optional)
}