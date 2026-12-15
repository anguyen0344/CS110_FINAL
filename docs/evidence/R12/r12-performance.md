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
## Slow frame investigation

In the ShadowsOff capture, frame 9650 reported 32.730 ms of GPU time
against a 16.667 ms target. CPU active time was 0.772 ms.
DXGI.WaitOnSwapChain appeared among the top markers, but this
capture did not isolate a specific rendering pass as the cause.

[Profiler detail for frame 9650](r12-gpu-spike-9650.png)
## Resolution test

I tested the same Windows build at 1920×1080 and 1280×720 in windowed
mode, with shadows enabled. At 720p, median frame time dropped from
11.134 ms to 4.865 ms, and the share of GPU frames over the 60 FPS
target dropped from 3% to 1%.

The 1080p capture had an unexplained 4.1-second outlier, so I used
median frame time and the share of frames over target for comparison.
In this test, 720p performed better at the cost of lower image resolution.

- [1080p capture](r12-1080p.png)
- [720p capture](r12-720p.png)
## Final build verification

I set the default Windows build to 1280×720 in windowed mode.
I rebuilt the game and confirmed that double-clicking the executable
opened it at 1280×720 without command-line arguments.

[720p launch verification](r12-default-720p-launch.png)
I also completed the Beacon mission in the new build