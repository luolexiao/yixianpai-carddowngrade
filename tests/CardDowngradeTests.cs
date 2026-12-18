using Xunit;
using Yx.ModSdk.Testing;
using Yx.Shared;
using CardDowngrade;

public class CardDowngradeTests
{
    [Fact]
    public void EnemySideDecidesTheOtherSide()
    {
        Assert.Equal(EnemySide.Right, EnemySide.Decide(true, false));
        Assert.Equal(EnemySide.Left, EnemySide.Decide(false, true));
        Assert.Equal(EnemySide.None, EnemySide.Decide(true, true));
        Assert.Equal(EnemySide.None, EnemySide.Decide(false, false));
    }

    [Fact]
    public void ModLoads()
    {
        using (TestHost host = TestHost.Start(gameVersion: "1.0.0"))
        {
            ModMain mod = host.Load<ModMain>("com.lejiu.carddowngrade", "0.3.1");
            Assert.NotNull(mod);
            Assert.Equal(ModStates.Running, host.Find("com.lejiu.carddowngrade").State);
            Assert.Contains(host.Logs("com.lejiu.carddowngrade"), l => l.Msg.Contains("卡牌降级已加载"));
        }
    }
}
