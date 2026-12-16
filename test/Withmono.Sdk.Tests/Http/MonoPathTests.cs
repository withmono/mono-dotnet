using System;
using Withmono.Sdk.Http;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Http
{
    public class MonoPathTests
    {
        [Fact]
        public void Required_rejects_only_null()
        {
            var ex = Should.Throw<ArgumentException>(() => MonoPath.Required(null, "amount", "request"));
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith("amount is required.");

            Should.NotThrow(() => MonoPath.Required("", "amount", "request"));
            Should.NotThrow(() => MonoPath.Required(0, "amount", "request"));
            Should.NotThrow(() => MonoPath.Required(false, "amount", "request"));
        }
    }
}
