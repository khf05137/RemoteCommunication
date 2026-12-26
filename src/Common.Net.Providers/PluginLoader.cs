using System;
using System.IO;
using System.Reflection;

namespace Common.Net.Providers
{
    internal static class PluginLoader
    {
        internal static TProvider Load<TProvider>(string file, string typeName) where TProvider : class
        {
            if (string.IsNullOrWhiteSpace(file) || string.IsNullOrWhiteSpace(typeName) ||
                file.IndexOfAny(new[] { '/', '\\', ':' }) >= 0 || file != Path.GetFileName(file) ||
                !file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Specify a DLL file name and a full provider type name.");

            var current = typeof(PluginLoader).Assembly;
            var assembly = string.Equals(file, current.GetName().Name + ".dll", StringComparison.OrdinalIgnoreCase)
                ? current
                : LoadExternal(file);
            var type = assembly.GetType(typeName, throwOnError: true);
            if (type.Assembly != assembly || !type.IsVisible || type.IsAbstract ||
                type.ContainsGenericParameters || !typeof(TProvider).IsAssignableFrom(type) ||
                type.GetConstructor(Type.EmptyTypes) == null)
                throw new ArgumentException("Expected a public provider with a default constructor implementing " + typeof(TProvider).FullName + ".");
            return (TProvider)Activator.CreateInstance(type);
        }

        static Assembly LoadExternal(string file)
        {
            var directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");
            var path = Path.Combine(directory, file);
            if (!File.Exists(path)) throw new FileNotFoundException("Missing provider: " + file, path);
            if (((File.GetAttributes(directory) | File.GetAttributes(path)) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Plugin links are not supported.");

            return Assembly.LoadFrom(path);
        }
    }
}
