# c2cs

Converts the box3d C sources to C# in the style of Box2D.NET. Needs Python 3, `zig` on the path (for its clang)
and a box3d checkout next to Box3D.NET. `B3_SRC` and `B3_WORK` override the locations, see `paths.py`.

```
python prep.py   # after an update of box3d: preprocess the sources and cache the clang AST in .work (about 400 MB)
python gen.py    # write the C# files
```

`gen.py` overwrites every file that has the line "Generated from box3d". Change the converter, not those files.
All other files are written by hand and `gen.py` leaves them alone.

| File | Purpose |
| --- | --- |
| `prep.py` | Prepares the sources, runs clang and stores the pruned AST |
| `load.py` | Loads the AST |
| `tr.py` | Decides for each pointer what it becomes: class, `ref`, `Span`, array, `B3Slice`, object |
| `emit.py` | Expressions and statements |
| `gen.py` | Types, files, usings, documentation comments |
| `nunit.py` | Turns the C tests into NUnit tests |
| `simd.py` | Translates `simd_sse2.h` and `simd_avx2.h` |
| `conf.py` | Choices: class or struct, names, files and functions to skip |
| `patches.py` | Regex fixes for one function (`P`) or all of them (`G`) |
| `manual/*.cs` | Hand written replacements for single functions or types |
| `list_*.py` | Reports used while working on the converter |

`.work/problems.txt` lists the places where the converter was unsure. A patch or a manual fragment covers each of
them, the generated code has no `FIXME` left. After an update of box3d check that this is still so.

`../compare/compare.sh w 300` steps a scene in C and in C# and reports the first step that differs.
