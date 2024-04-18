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
    
    // install ctrl-c handler to shutdown worker
    Console.CancelKeyPress += ConsoleOnCancelKeyPress;
    
    // create workers
    var worker1 = new Thread(DoSomeWork);
    var worker2 = new Thread(DoSomeWork);

    // start the worker thread and pass it the token
    worker1.Start(_cts.Token);
    worker2.Start(_cts.Token);

    // blocks until workers are finished
    worker1.Join();
    worker2.Join();
    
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
