namespace ThreadShutdown;

public sealed class Program : IDisposable
{
  private readonly CancellationTokenSource _cts = new();

  public static void Main(string[] args)
  {
    using var prgm = new Program();
    prgm.Run(args);
  }

  private void Run(string[] args)
  {
    Console.WriteLine("Starting");

    // install ctrl-c handler to shutdown workers
    Console.CancelKeyPress += ConsoleOnCancelKeyPress;

    // create & start workers
    var worker1 = Task.Factory.StartNew(() => DoSomeWork(_cts.Token));
    var worker2 = Task.Factory.StartNew(() => DoSomeWork(_cts.Token));

    // blocks until workers are finished
    Task.WaitAll(worker1, worker2);

    Console.WriteLine("Finished");
  }

  private void ConsoleOnCancelKeyPress(object? sender, ConsoleCancelEventArgs e)
  {
    e.Cancel = true;
    _cts.Cancel();

    Console.WriteLine("Console cancelled");
  }

  public void Dispose()
  {
    _cts.Dispose();

    Console.WriteLine("Disposed");
  }

  private static void DoSomeWork(object? obj)
  {
    var token = (CancellationToken) obj;

    while (true)
    {
      if (token.IsCancellationRequested)
      {
        Console.WriteLine($"  cancellation requested  [{Thread.CurrentThread.ManagedThreadId}]...");

        // Perform cleanup if necessary.
        //...
        // Terminate the operation.

        break;
      }

      // Simulate some work.
      Thread.Sleep(1000);
      Console.WriteLine($"  work [{Thread.CurrentThread.ManagedThreadId}]...");
    }
  }
}
