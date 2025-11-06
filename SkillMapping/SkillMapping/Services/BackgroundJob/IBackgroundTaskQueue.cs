namespace SkillMapping.Services.BackgroundJob
{
    public interface IBackgroundTaskQueue
    {
        public Task QueueBackgroundWorkItemAsync(Func<CancellationToken, Task> workItem, CancellationToken token);
        public Task<Func<CancellationToken, Task>?> DequeueAsync(CancellationToken cancellationToken);

    }

}
