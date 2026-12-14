# AddisEats Day 18 — Concurrency & Background Jobs

Eight exercises against the capstone. Exercise 6 is the one that matters — a concurrency bug you cause deliberately teaches more than any amount of reading. One commit each.

1. **Job map**: Write the job map into your README, deciding the queue and the loss consequence for every piece of deferred work in your API.
2. **Bounded queue**: Add a bounded `Channel<T>` job queue registered as a singleton, and a `NotificationWorker` `BackgroundService` reading from it.
3. **Scoped dependencies**: Resolve scoped dependencies in the worker with `IServiceScopeFactory`, one scope per job. First try injecting the `DbContext` directly and record the startup error.
4. **Deferred email**: Move the Day 65 email send out of the request path: the controller enqueues, returns `201`, and the worker sends. Measure the response time before and after.
5. **Orphaned-file sweeper**: Add the hourly orphaned-file sweeper from Day 64, passing the stopping token to `Task.Delay`, and confirm the app shuts down immediately.
6. **Concurrency bug**: Register a singleton counter with a plain `_count++` increment. Fire fifty concurrent requests and record the count. Fix it with `Interlocked` and repeat.
7. **Blocking calls**: Search your solution for `.Result` and `.Wait()`. Fix every occurrence and record how many you found.
8. **Cancellation tokens**: Enqueue a job passing the request `CancellationToken`. Observe what happens, explain it in one line, and fix it.

## Commit discipline

Make one commit for each exercise. Record measurements, observed errors, and test results in the relevant documentation before committing.
