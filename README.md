# Warudo Node Graph Benchmarking Plugin
This plugin adds nodes for benchmarking node graphs.  
It works by creating uniquely named timers before parts of your graph that you want to benchmark then stopping those timers and later aggregating the values.

<img width="419" height="413" alt="image" src="https://github.com/user-attachments/assets/17f8eaa4-d28d-4297-b239-a1f76d94a0c4" />

This plugin adds a `Benchmarker` asset which stores and displays the benchmarking data. You can start a benchmark either from here or from the `Begin/End Benchmarking` nodes.

<img width="310" height="288" alt="image" src="https://github.com/user-attachments/assets/a6ba91f4-eed7-480f-a1da-1b7c45bd80be" />


This plugin also adds the following nodes:  
<img width="387" height="331" alt="warudo-client-electron_2026-03-07_15-04-48" src="https://github.com/user-attachments/assets/bd1b4a5c-dc20-46cc-b4b3-8d8a5671c5be" />
- `Begin Timed Block`: If a benchmark is running, begin a named time block.  
This starts a timer until an `End Timed Block` node with the same name is encountered. Put this node before the parts of a graph you want to analyze.
- `End Timed Block`: If a benchmark is running, ends the last started timed block with the same name. Put this after the parts of a graph you want to analyze.
- `Being Benchmarking`: This node begins a benchmark and makes the timed block nodes start work.
- `End Benchmarking`: This node ends a running benchmark and stores it's data in the `Benchmarker` asset.

> [!Note]
> If a benchmark is not running, the `Being Timed Block` and `End Timed Block` nodes don't do anything so, you can use them as passthrough nodes.

This plugin can also be found on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3680404292).
