# Yuzu Switch Emulator (`v1821`)

Portable configuration reference and shader-cache audit utility for running legally dumped Switch titles across **Vulkan** and **OpenGL** backends, aligned with active community continuations (**Citron**, **Eden**, **Sudachi**, and **Sumi**).

<table>
  <tr>
 <img width="280" height="280" alt="images1" src="https://github.com/user-attachments/assets/e872c161-9910-4d2f-8e5f-f4f0e720add2" />
<img width="640" height="360" alt="images2" src="https://github.com/user-attachments/assets/730f9335-f423-4346-94b8-0aa842ae4f69" />

</table>

## Backend & Cache Guidance

| Area | Recommended Setting |
| --- | --- |
| **Default Pipeline** | **Vulkan** with asynchronous shader compilation (`configs/vulkan_async.ini`) to minimize draw-call stalls |
| **Legacy Fallback** | **OpenGL** reserved strictly for older GPU drivers or isolated Vulkan geometry quirks |
| **Cold Shader Cache** | Initial stutters fade as the disk pipeline cache populates across AMD Radeon and NVIDIA drivers |
| **Fork Portability** | Directory structure matches **Citron**, **Eden**, **Sudachi**, and **Sumi** drop-in layouts |

<p align="center">
<img width="800" height="492" alt="images3" src="https://github.com/user-attachments/assets/e28d292e-bd56-4f14-a54e-297a6183b1a1" />


## Auditing Local Shader Caches (C# / .NET 8)

Bring `prod.keys` and system firmware dumped strictly from your own console hardware. Inspect local shader cache directory sizes before migrating profiles across forks:

```powershell
dotnet run --project ShaderAudit.csproj -- path/to/shader_cache
```

<p align="center">
<img width="1024" height="640" alt="images4" src="https://github.com/user-attachments/assets/9d6f65ed-f5cb-4785-a007-1bde4343beef" />

