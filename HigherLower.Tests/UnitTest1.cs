using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;
using NUnit.Framework;

namespace HigherLower.Tests;

public class GameTests : PageTest
{
    [SetUp]
    public async Task Setup()
    {
        await Page.GotoAsync("http://localhost:5000/AntiqueAncient/");
    }

    [Test]
    public async Task NewGame_Works()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "New Game" }).ClickAsync();
        await Expect(Page.Locator("h1")).ToBeVisibleAsync();
    }

    [Test]
    public async Task AfterButton_Works()
    {
        await Page.Locator("button").Filter(new() { HasText = "After" }).ClickAsync();
        await Expect(Page.Locator("h1")).ToBeVisibleAsync();
    }

    [Test]
    public async Task BeforeButton_Works()
    {
        await Page.Locator("button").Filter(new() { HasText = "Before" }).ClickAsync();
        await Expect(Page.Locator("h1")).ToBeVisibleAsync();
    }
}
