
// https://devblogs.microsoft.com/dotnet/simpler-xaml-in-dotnet-maui-10/#disambiguating-types
// https://learn.microsoft.com/en-us/dotnet/maui/xaml/fundamentals/get-started?view=net-maui-10.0

// Global definitions for XML namespaces in a .NET MAUI application
[assembly: XmlnsDefinition("http://schemas.microsoft.com/dotnet/maui/global", "Sandbox")]
[assembly: XmlnsDefinition("http://schemas.microsoft.com/dotnet/maui/global", "Sandbox.Models")]
[assembly: XmlnsDefinition("http://schemas.microsoft.com/dotnet/maui/global", "Sandbox.Models.Fonts")]
[assembly: XmlnsDefinition("http://schemas.microsoft.com/dotnet/maui/global", "Sandbox.ViewModels")]
[assembly: XmlnsDefinition("http://schemas.microsoft.com/dotnet/maui/global", "Sandbox.Components")]
[assembly: XmlnsDefinition("http://schemas.microsoft.com/dotnet/maui/global", "Sandbox.Views")]

// External libraries
//[assembly: XmlnsDefinition(
//    "http://schemas.microsoft.com/dotnet/maui/global",
//    "CommunityToolkit.Maui.Behaviors",
//    AssemblyName = "CommunityToolkit.Maui")]

//[assembly: XmlnsDefinition(
//    "http://schemas.microsoft.com/dotnet/maui/global",
//    "CommunityToolkit.Maui.Converters",
//    AssemblyName = "CommunityToolkit.Maui")]

//[assembly: XmlnsDefinition(
//    "http://schemas.microsoft.com/dotnet/maui/global",
//    "Syncfusion.Maui.Toolkit.Themes",
//    AssemblyName = "Syncfusion.Maui.Toolkit")]

//[assembly: XmlnsDefinition(
//    "http://schemas.microsoft.com/dotnet/maui/global",
//    "Syncfusion.Maui.Toolkit.ProgressBar",
//    AssemblyName = "Syncfusion.Maui.Toolkit")]

//[assembly: XmlnsDefinition(
//    "http://schemas.microsoft.com/dotnet/maui/global",
//    "Syncfusion.Maui.Toolkit.BottomSheet",
//    AssemblyName = "Syncfusion.Maui.Toolkit")]
