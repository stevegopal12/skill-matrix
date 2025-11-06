using System.Threading.Channels;

namespace SkillMapping.Services.BackgroundJob
{
    public class BackgroundTaskQueue: IBackgroundTaskQueue
    {
        private readonly Channel<Func<CancellationToken, Task>> _queue;// = Channel.CreateUnbounded<Func<CancellationToken, Task>>();

        public BackgroundTaskQueue()
        {
            var options = new UnboundedChannelOptions { SingleReader = true, SingleWriter = false };
            _queue = Channel.CreateUnbounded<Func<CancellationToken, Task>>(options);
        }

        public async Task QueueBackgroundWorkItemAsync(Func<CancellationToken, Task> workItem, CancellationToken token)
        {
            if (workItem == null) throw new ArgumentNullException(nameof(workItem));
            _queue.Writer.TryWrite(workItem);
            //await _queue.Writer.WriteAsync(workItem, token);
        }

        public async Task<Func<CancellationToken, Task>> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }

    }
}
