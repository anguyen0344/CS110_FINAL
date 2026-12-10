using NUnit.Framework;

public class MissionRangeTests
{
    [TestCase(1.5f, true)]
    [TestCase(2f, true)]
    [TestCase(2.5f, false)]
    public void IsInRange_ReturnsExpectedResult(float distance, bool expected)
    {
        bool actual = MissionRange.IsInRange(distance, 2f);
        Assert.That(actual, Is.EqualTo(expected));
    }
}