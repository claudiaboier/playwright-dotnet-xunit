using System.IO.Enumeration;
using EaFramework.Config;
using EaFramework.Driver;
using Microsoft.Playwright;

public interface ITestFixtureBase
{
    Task NavigateToUrl();
    Task TakeScreenshot(string filename);
}

public class TestFixtureBase : ITestFixtureBase
{
    private readonly IPlaywrightDriver _playwrightDriver;
    private readonly TestSettings _testSettings;
    private readonly Task<IPage> _page;

    public TestFixtureBase(IPlaywrightDriver playwrightDriver, TestSettings testSettings)
    {
        _playwrightDriver = playwrightDriver;
        _testSettings = testSettings;
        _page = _playwrightDriver.Page;
    }

    public async Task NavigateToUrl() => await (await _page).GotoAsync(_testSettings.ApplicationUrl);
    public async Task TakeScreenshot(string filename) => await (await _page).ScreenshotAsync(new PageScreenshotOptions { Path = filename, FullPage = true });
}