using Aquality.Selenium.Core.Applications;
using Aquality.Selenium.Core.Configurations;
using Aquality.Selenium.Core.Elements;
using Aquality.Selenium.Core.Elements.Interfaces;
using Aquality.Selenium.Core.Localization;
using Aquality.Selenium.Core.Utilities;
using Aquality.Selenium.Core.Visualization;
using Aquality.Selenium.Core.Waitings;
using Microsoft.Extensions.DependencyInjection;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;

namespace Aquality.Selenium.Core.Tests.Applications.WindowsApp.Elements
{
    public abstract class WindowElement : Element
    {
        protected WindowElement(By locator, string name) : base(locator, name, ElementState.Displayed)
        {
        }

        protected override IElementActionRetrier ActionRetrier => AqualityServices.ServiceProvider.GetRequiredService<IElementActionRetrier>();

        protected override IApplication Application => AqualityServices.Application;

        protected override IElementCacheConfiguration CacheConfiguration => AqualityServices.ServiceProvider.GetRequiredService<IElementCacheConfiguration>();

        protected override IConditionalWait ConditionalWait => AqualityServices.ServiceProvider.GetRequiredService<IConditionalWait>();

        protected override IElementFactory Factory => AqualityServices.ServiceProvider.GetRequiredService<IElementFactory>();

        protected override IElementFinder Finder => AqualityServices.ServiceProvider.GetRequiredService<IElementFinder>();

        protected override IImageComparator ImageComparator => AqualityServices.ServiceProvider.GetRequiredService<IImageComparator>();

        protected override ILocalizedLogger LocalizedLogger => AqualityServices.ServiceProvider.GetRequiredService<ILocalizedLogger>();

        protected override ILocalizationManager LocalizationManager => AqualityServices.ServiceProvider.GetRequiredService<ILocalizationManager>();

        public override string GetAttribute(string attr)
        {
            LogElementAction("loc.el.getattr", attr);
            var value = DoWithRetry(() => (GetElement() as AppiumElement).GetProperty(attr));
            LogElementAction("loc.el.attr.value", attr, value);

            return value;
        }
    }
}
