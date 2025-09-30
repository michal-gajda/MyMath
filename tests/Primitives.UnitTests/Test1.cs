using Shouldly;

namespace MyMath.Primitives.UnitTests;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void TestMethod1()
    {
        var n1 = new Number(1.99m, 2);
        var n2 = new Number(0.01m, 2);
        var sum = n1 + n2;

        sum.ShouldBe(new Number(2.00m, 2));
    }
}
