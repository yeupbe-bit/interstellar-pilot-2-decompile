# Interstellar Pilot 2 - C#-like pseudocode decompilation

C#-like pseudocode of the game **Interstellar Pilot 2** (Android, by Pixelfactor), reconstructed from the
Unity IL2CPP arm64-v8a build. Every class in the game's own assemblies has one `.cs`-style file in
[`decompiled/`](decompiled/).

> **Note:** This dump is for learning and reference only. It is not the original source code and it is not a
> rebuild of the game. It cannot be compiled or used to run the game. All game assets, binaries and the APK
> itself are not included in this repository.

For a guided tour of the code, including the assemblies, runtime structure, main game systems and the save
format, read [`docs/CODE-GUIDE.md`](docs/CODE-GUIDE.md).

## Game / build

- **Game:** Interstellar Pilot 2 (Pixelfactor)
- **Package:** `com.pixelfactor.interstellarpilot2`
- **APK version:** 2.0.61 (versionName from `AndroidManifest.xml`; APK zip entries dated 2025-10-10)
- **Engine:** Unity IL2CPP, Android, ABI **arm64-v8a**
- **Files used:** `lib/arm64-v8a/libil2cpp.so` (61.9 MB), `assets/bin/Data/Managed/Metadata/global-metadata.dat` (9.77 MB, magic `0xFAB11BAF`, metadata version 29)
- **Input metadata:** the APK already contained Il2CppDumper output made by the uploader: `lib/arm64-v8a/dump.cs`, `script.json`, `il2cpp.h`, `stringliteral.json` and `DummyDll/*.dll`. These were used as the metadata source; the APK and all of these large files were kept out of this repository.

## Toolchain

- Python 3.12
- [capstone](https://www.capstone-engine.org/) 5.0.7 (ARM64 disassembly)
- [pyelftools](https://github.com/eliben/pyelftools) (ELF program headers, `.rela.dyn` / `.rela.plt` relocations, `.dynsym`)
- Il2CppDumper output (`dump.cs`, `script.json`, `stringliteral.json`) supplies class/field/method declarations, method RVAs, generic instantiations and metadata-usage tables.

No Java/Ghidra runtime was available in the workspace, so a small custom ARM64-to-pseudocode lifter was written for
this job. The scripts are included in [`tools/`](tools/) for transparency:

- `tools/parse_dump.py` - parses `dump.cs` into structured classes, fields, properties, methods, RVAs and generic instantiations.
- `tools/lifter.py` - disassembles each method with capstone, builds a reachable control-flow graph, computes register liveness, and lifts instructions into C#-like statements.
- `tools/generate.py` - emits one `.cs` file per class, plus the manifest.

## How the pseudocode is generated

1. `dump.cs` is parsed to get every class (name, namespace, base type, fields with offsets, properties, methods, `// RVA`/`Offset`, and `GenericInstMethod` concrete instantiations).
2. For each method, the code range is disassembled from its RVA (bounded by the next known method or 32 KB).
3. Only instructions reachable from the method entry are kept. Direct branches, `cbz/cbnz/tbz/tbnz`, calls and returns are followed; data and padding are dropped.
4. Register liveness is computed over the reachable CFG. Values are propagated symbolically inside basic blocks and materialized as variables only where they are live across labels, branches or calls.
5. Instructions are lifted into C#-like statements and expressions:
   - `bl` targets are resolved through `script.json` to the original method name (e.g. `UnityEngine.Object.op_Inequality(...)`), with argument registers named from the `dump.cs` signature (`this`, real parameter names).
   - `adrp` + `ldr` loads through the GOT are resolved via ELF relocations to IL2CPP metadata usages: string literals become `"text"`, type usages become `typeof(Type)`, method usages become `methodof(...)`, using `script.json` and `stringliteral.json`.
   - Accesses through `this` use the field names and offsets from `dump.cs` (e.g. `this.TargetSector`); other memory accesses are shown as `MEM32(ptr + 0x18)`.
   - Known IL2CPP runtime helpers get names such as `IL2CPP_RUNTIME_CLASS_INIT`, `IL2CPP_RUNTIME_CLASS_INIT_SLOW`, `IL2CPP_THROW_NULL_REFERENCE` and `IL2CPP_WRITE_BARRIER`; imported libc/libm functions are named from `.dynsym` (e.g. `sinf`).
   - Branches become labels and `if (...) goto L_...`; loops stay as labels plus backward `goto`.
   - Floating-point operations become `+`, `*`, `sinf(...)`, comparisons and `? :` expressions.

## Layout

```
decompiled/<Assembly>/<Namespace as folders>/<Class>.cs
decompiled/<Assembly>/_Global/<Class>.cs   (nested / compiler-generated types, whose dump.cs namespace is empty)
manifest.json                              (counts per assembly and totals)
tools/                                     (generator scripts)
```

Each file starts with the assembly, namespace and `TypeDefIndex`, then the class declaration as in `dump.cs`
(fields with offsets, properties, method signatures). Each method is preceded by its `// RVA`/`Offset` and contains
the lifted body. Abstract / interface methods with no native body show `RVA: -1`. Generic instantiations that have
their own compiled address are emitted as extra bodies with a `// GenericInstMethod: ...` header.

## Manifest and counts

Game assemblies: **11**. Classes: **2,919**. Methods declared: **21,893**. Methods with native code (RVA): **21,553**.
Generic instantiations: **721**. Total method bodies decompiled: **22,274**. Lifted instructions: **1,175,290**.
Lifter errors: **0**.

| Assembly | Classes | Methods declared | Methods with RVA | Generic instantiations | Bodies decompiled |
|---|---:|---:|---:|---:|---:|
| `Assembly-CSharp.dll` | 13 | 76 | 76 | 0 | 76 |
| `Pixelfactor.IP.Android.dll` | 2 | 17 | 17 | 0 | 17 |
| `Pixelfactor.IP.Avatars.dll` | 24 | 53 | 52 | 2 | 54 |
| `Pixelfactor.IP.Common.dll` | 56 | 5 | 2 | 0 | 2 |
| `Pixelfactor.IP.OutlawNamesGenerator.dll` | 10 | 45 | 45 | 0 | 45 |
| `Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll` | 142 | 2358 | 2352 | 12 | 2364 |
| `Pixelfactor.IP.SavedGames.V2.Model.dll` | 327 | 1964 | 1963 | 0 | 1963 |
| `Pixelfactor.IP.SpaceUnity.dll` | 12 | 14 | 14 | 0 | 14 |
| `Pixelfactor.IP.dll` | 2323 | 17291 | 16993 | 650 | 17643 |
| `Pixelfactor.Math.dll` | 2 | 19 | 19 | 0 | 19 |
| `Pixelfactor.Unity.Utils.dll` | 8 | 51 | 20 | 57 | 77 |
| **Total** | **2919** | **21893** | **21553** | **721** | **22274** |

Method-level index: not committed (22k rows); the full per-assembly breakdown is in `manifest.json`.

## Assemblies skipped

The APK contains 80 assemblies in total. Only the game's own assemblies were decompiled (11 above: all
`Pixelfactor.*` assemblies plus `Assembly-CSharp`). The other **69** assemblies are Unity engine modules, .NET/System
libraries, and third-party packages that ship with Unity/IL2CPP and are not game logic, for example `mscorlib.dll`,
`System.*.dll`, `UnityEngine.*.dll`, `Unity.*.dll`, `Newtonsoft.Json.dll`, `Unity.TextMeshPro.dll`,
`Mono.Security.dll`, `Fingers.dll`, `UnityUIExtensions.dll`, `SimpleFileBrowser.Runtime.dll`,
`CrystalFramework.dll`, `NativeFilePicker.Runtime.dll`, `Imphenzia.SpaceForUnity.dll`, `__Generated`. They were skipped to keep the repository focused on the game's code. Their full list is
in `manifest.json` under `skipped_assemblies`.

## Known limits

- This is **pseudocode**, not compilable C#. Types are not inferred for locals; casts and struct layouts are not reconstructed.
- Control flow is not structured back into `if/else/while/for`; it uses labels and `goto` (conditionals are shown as `if (cond) goto label;`).
- Virtual and interface calls appear as `INDIRECT_CALL(target)(args)`; switch jump tables appear as an indirect jump comment. Some switch statements therefore have no resolved targets.
- Field names are resolved only for the declaring class (`this.Field`); inherited fields and fields of other object types appear as raw offsets such as `MEM64(x21 + 0x40)`.
- Static field and runtime-initialization globals appear as raw absolute addresses, e.g. `*(0x3B09CB4)`.
- Metadata usages loaded through the GOT appear as `&slot(...)` until dereferenced; string/type/method usages are shown with `/* string literal */`, `typeof(...)`, `methodof(...)`.
- Exception handling (try/catch/finally landing pads) is not reconstructed; throw helpers appear as calls.
- Inlined compiler/generic shared methods show the shared generic name in call targets (e.g. `List<object>.get_Item` while the metadata usage says `List<GameObject>.get_Item`).
- Methods with no RVA (`RVA: -1`, abstract/interface/extern) have no body. One-time compiler-generated thunks not listed in `dump.cs` are not emitted as separate files.
- The lifter was built and run in a 2-core, 4 GB cloud workspace; no JVM/Ghidra was available, so output quality comes from a custom heuristic lifter rather than a full decompiler.
- No attempt was made to compile, run or verify semantic equivalence of the pseudocode.
