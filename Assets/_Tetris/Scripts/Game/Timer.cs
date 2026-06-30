public class Timer
{
    private float _baseTime;
    private float _timeLeft;

    public float TimeLeft => _timeLeft;

    public Timer(float baseTime) { _baseTime = baseTime; _timeLeft = _baseTime; }
    public void Tick(float deltaTime) => _timeLeft -= deltaTime;
    public bool IsFinished() => _timeLeft < 0f;
    public void Reset() => _timeLeft = _baseTime;
}
