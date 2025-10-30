using System.Threading;

namespace WeatherCheck.Api.Services;

// Thread-safe request counter to simulate "every 5th request fails"
public class RequestCounter
{
    private long _counter = 0;

    public long Increment()
    {
        return Interlocked.Increment(ref _counter);
    }

    public long Current => Interlocked.Read(ref _counter);

    public void Reset() => Interlocked.Exchange(ref _counter, 0);
}
