using System.Reflection;

#if VEXI_CLIENT_RTV
[assembly: AssemblyTitle("RTV IO TEST")]
[assembly: AssemblyProduct("RTV IO TEST")]
#elif VEXI_CLIENT_EMS
[assembly: AssemblyTitle("EMS IO TEST")]
[assembly: AssemblyProduct("EMS IO TEST")]
#elif VEXI_CLIENT_SRM
[assembly: AssemblyTitle("SRM IO TEST")]
[assembly: AssemblyProduct("SRM IO TEST")]
#else
[assembly: AssemblyTitle("VEXI IO TEST")]
[assembly: AssemblyProduct("VEXI IO TEST")]
#endif