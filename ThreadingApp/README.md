# Threading vs Async/Await Lab (C#)

A small console lab that demonstrates the difference between traditional multi-threading and async/await for running concurrent tasks in C#.

## What it does

The program runs the same simulated workload (5 tasks, each "working" for 2 seconds) using two different approaches, and prints how long each approach takes:

1. **Threading (blocking)** — spins up 5 `Thread` objects, each running a blocking `Thread.Sleep(2000)` call, then waits for all of them with `Thread.Join()`.
2. **Async/Await (non-blocking)** — runs 5 async tasks using `await Task.Delay(2000)`, then waits for all of them with `Task.WhenAll()`.

Both approaches complete in roughly the same wall-clock time (~2 seconds) since the work runs concurrently either way — but async/await does it without dedicating a full OS thread to each task, which matters a lot more once you're dealing with real I/O (network calls, file access, database queries) instead of a simulated delay.

## Why it matters

| | Threading | Async/Await |
|---|---|---|
| Uses a full OS thread per task | Yes | No |
| Blocks the thread while "waiting" | Yes (`Thread.Sleep`) | No (`Task.Delay`) |
| Scales well to hundreds/thousands of concurrent operations | No | Yes |
| Best suited for | CPU-bound work | I/O-bound work |

## Requirements

- .NET SDK (6.0 or later recommended)

## Running it

```bash
dotnet run
```

You'll see output showing which thread each task runs on, when it starts/finishes, and the total elapsed time for each approach.

## Project structure

```
Program.cs   # Entry point and both simulations
```

## License

MIT (or update to whatever license fits your use case)