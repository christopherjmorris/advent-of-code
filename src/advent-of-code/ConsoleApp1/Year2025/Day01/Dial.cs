namespace ConsoleApp1.Year2025.Day01;

internal class Dial
{
    public enum Direction
    {
        Left,
        Right
    }

    private int _dialNumber;
    private int _timesPointedAtZeroAfterRotation = 0;
    private int _timesPointedAtZeroDuringRotation = 0;

    public Dial(int startingNumber)
    {
        _dialNumber = startingNumber;
    }

    public int DialNumber => _dialNumber;

    public int TimesPointedAtZeroAfterRotation => _timesPointedAtZeroAfterRotation;
    public int TimesPointedAtZeroDuringOrAfterRotation => _timesPointedAtZeroAfterRotation + _timesPointedAtZeroDuringRotation;

    public void Turn(Direction direction, int clicks)
    {
        switch (direction)
        {
            case Direction.Left:
                TurnLeft(clicks);
                break;
            case Direction.Right:
                TurnRight(clicks);
                break;
        }
    }

    private void TurnRight(int clicks)
    {
        _dialNumber += clicks;

        var timesWrapped = 0;
        while (99 < DialNumber)
        {
            _dialNumber -= 100;
            timesWrapped++;
        }

        _timesPointedAtZeroDuringRotation += (_dialNumber == 0) ? timesWrapped - 1 : timesWrapped;

        CheckForZero();
    }

    private void TurnLeft(int clicks)
    {
        var startedatZero = _dialNumber == 0;

        _dialNumber -= clicks;

        var timesWrapped = 0;
        while (DialNumber < 0)
        {
            _dialNumber += 100;
            timesWrapped++;
        }

        _timesPointedAtZeroDuringRotation += startedatZero ? timesWrapped - 1 : timesWrapped;

        CheckForZero();
    }

    private void CheckForZero()
    {
        if (_dialNumber == 0)
        {
            _timesPointedAtZeroAfterRotation++;
        }
    }
}