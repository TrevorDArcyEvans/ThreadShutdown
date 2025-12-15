# How to safely terminate a thread in C#

## Prerequisites
* .NET Core 8 or higher
* git

## Getting started

```bash
# clone repository
git clone ThreadShutdown
cd ThreadShutdown

# build code
dotnet build

# run code
dotnet run
# ctrl-c to safely terminate program
```

## Output

```bash
Starting
  work [6]...
  work [4]...
  work [6]...
  work [4]...
  work [6]...
  work [4]...
^CConsole cancelled
  work [4]...
  cancellation requested  [4]...
  work [6]...
  cancellation requested  [6]...
Finished
Disposed
```

## How it works
* pass a `CancellationToken` to each thread
  * which periodically checks `CancellationToken.IsCancellationRequested`
    * and cleans up any esources it has allocated
* don't forget to dispose of `CancellationTokenSource`
