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
    public int TimesPointedAtZeroDuringOrAfterRotation => _timesPointedAtZeroDuringRotation;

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
        while (99 < DialNumber)
        {
            _dialNumber -= 100;
            _timesPointedAtZeroDuringRotation++;
        }

        CheckForZero();
    }

    private void TurnLeft(int clicks)
    {
        _dialNumber -= clicks;
        while (DialNumber < 0)
        {
            _dialNumber += 100;
            _timesPointedAtZeroDuringRotation++;
        }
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