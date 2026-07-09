using Microsoft.AspNetCore.Mvc.Testing;
using TscspCore = TSCSP.Core;

namespace TscspMSTests.Factories
{
    public class TscspFactory : WebApplicationFactory<TscspCore.Program>
    {
    }
}

