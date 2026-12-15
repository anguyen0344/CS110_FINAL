# R12 – Performance Profiling

## Test setup

I first profiled ExplorerBeacon in the Unity Editor. One slow frame
spent 37.07 ms in EditorLoop, so I profiled a separate Windows
development build to measure the game outside the Editor.

[First Windows capture](r12-baseline-windows.png)

## Before and after

I compared two short walks around the Beacon in the Windows build.
The only setting I changed was Cast Shadows on PowerCellCover.

| Metric | Shadows on | Shadows off |
| --- | ---: | ---: |
| Mean rendering time | 1.239 ms | 1.189 ms |
| Median frame time | 10.125 ms | 10.178 ms |
| Maximum frame time | 34.275 ms | 34.972 ms |
| GPU frames over the 60 FPS target | 3% | 3% |

- [Before: shadows on](r12-windows-recheck.png)
- [After: shadows off](r12-windows-shadows-off.png)

## Result

Turning off the shadow reduced mean rendering time by 0.050 ms
in this test. Median frame time did not improve, and the percentage
of GPU frames over the target stayed the same. This test did not
show a clear overall performance improvement. I restored the original shadow setting.