using System.Net;
using TscspMSTests.Factories;
using Microsoft.VisualStudio.TestTools.UnitTesting;


namespace TscspMSTests
{
    [TestClass]
    public sealed class Tests
    {
        // Add token so tests can implement cancellation if needed. This is useful for long-running tests or when running in CI/CD pipelines.
        public TestContext TestContext { get; set; } = null!;
        public CancellationToken token = new CancellationTokenSource().Token;

        [TestMethod]
        public void ProgramFile_ContainsExpectedServiceAndMappingCalls()
        {
            // Explicit repository-root path from IDE state to reliably locate the file in CI/Developer machine.
            var programFile = Path.Combine(
                "C:\\", "Users", "squas", "source", "repos",
                "The-Super-Cool-Plan", "The-Super-Cool-School-Plan",
                "TSCSP.Core", "Program.cs");

            Assert.IsTrue(File.Exists(programFile), $"Expected Program.cs at '{programFile}'.");

            var content = File.ReadAllText(programFile);

            // Verify the key configuration and mapping lines from the selected section exist.
            StringAssert.Contains("AddDbContext<CollectionDbContext>", content);
            StringAssert.Contains("AddRazorPages()", content);
            StringAssert.Contains("MapStaticAssets()", content);
            StringAssert.Contains("WithStaticAssets()", content);
            StringAssert.Contains("app.Run()", content);
        }

        private static TscspFactory _factory = null!;
        private static HttpClient _client = null!;

        [ClassInitialize]
        public static void Init(TestContext context)
        {
            _ = context; // Avoid unused parameter warning
            _factory = new TscspFactory();
            _client = _factory.CreateClient();
        }

        [TestMethod]
        public async Task Get_IndexPage_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]
        public async Task RazorPages_AreMappedCorrectly()
        {
            var response = await _client.GetAsync("/Index", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
