using System;
using System.IO;

var dir = args.Length > 0 ? args[0] : "shader_cache";
if (!Directory.Exists(dir))
{
    Console.Error.WriteLine($"Shader cache directory not found: {dir}");
    return 1;
}

long bytes = 0;
int files = 0;
foreach (var f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
{
    bytes += new FileInfo(f).Length;
    files++;
}
Console.WriteLine($"OK {dir}: {files} cache files ({bytes / (1024.0 * 1024.0):F2} MB)");
return 0;
