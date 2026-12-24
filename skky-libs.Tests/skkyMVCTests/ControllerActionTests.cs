#if NETFRAMEWORK
using System.Linq;
using System.Web.Mvc;
using skkyMVC.Controllers;
using Xunit;

namespace skky.Tests.skkyMVCTests
{
    public class ControllerActionTests
    {
        // Every site derives its controllers from this one, so an action here is a web address on all of them.
        [Fact]
        public void SkkyController_OffersNoActions()
        {
            var actions = new ReflectedControllerDescriptor(typeof(skkyController)).GetCanonicalActions()
                .Cast<ReflectedActionDescriptor>()
                .Where(x => !x.MethodInfo.IsDefined(typeof(NonActionAttribute), true));

            Assert.Empty(actions.Select(x => x.ActionName));
        }
    }
}
#endif
