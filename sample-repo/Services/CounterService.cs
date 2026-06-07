namespace SampleRepo.Services;

public class CounterService
{
    // `Count++` không atomic. 2 thread đồng thời tăng có thể lose update.
    // Đăng ký Singleton trong DI → shared state.
    public int Count { get; private set; }

    public void Increment() => Count++;
    public void Reset() => Count = 0;
}
