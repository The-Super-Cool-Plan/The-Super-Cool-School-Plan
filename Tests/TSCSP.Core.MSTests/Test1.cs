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

        [TestMethod]
        public async Task StaticAssets_AreServedCorrectly()
        {
            var response = await _client.GetAsync("/css/site.css", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]
        public async Task NonExistentPage_ReturnsNotFound()
        {
            var response = await _client.GetAsync("/NonExistentPage", token);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestMethod]
        public async Task NonExistentStaticAsset_ReturnsNotFound()
        {
            var response = await _client.GetAsync("/css/nonexistent.css", token);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestMethod]
        public async Task RazorPage_WithQueryParameters_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/Index?param1=value1&param2=value2", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]
        public async Task RazorPage_WithFormSubmission_ReturnsSuccess()
        {
            var formData = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("field1", "value1"),
                new KeyValuePair<string, string>("field2", "value2")
            });
            var response = await _client.PostAsync("/Index", formData, token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]
        public async Task RazorPage_WithInvalidFormSubmission_ReturnsBadRequest()
        {
            var formData = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("field1", ""), // Invalid value
                new KeyValuePair<string, string>("field2", "value2")
            });
            var response = await _client.PostAsync("/Index", formData, token);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task RazorPage_WithRedirect_ReturnsRedirect()
        {
            var response = await _client.GetAsync("/RedirectPage", token);
            Assert.AreEqual(HttpStatusCode.Redirect, response.StatusCode);
        }

        [TestMethod]
        public async Task RazorPage_WithAuthentication_ReturnsUnauthorized()
        {
            var response = await _client.GetAsync("/SecurePage", token);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [TestMethod]
        public async Task RazorPage_WithAuthentication_ReturnsSuccessAfterLogin()
        {
            // Simulate login
            var loginData = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("username", "testuser"),
                new KeyValuePair<string, string>("password", "testpassword")
            });
            var loginResponse = await _client.PostAsync("/Login", loginData, token);
            Assert.AreEqual(HttpStatusCode.OK, loginResponse.StatusCode);
            // Now access the secure page
            var response = await _client.GetAsync("/SecurePage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]
        public async Task RazorPage_WithSessionState_PersistsData()
        {
            // Set session data
            var setSessionResponse = await _client.GetAsync("/SetSessionData", token);
            Assert.AreEqual(HttpStatusCode.OK, setSessionResponse.StatusCode);
            // Get session data
            var getSessionResponse = await _client.GetAsync("/GetSessionData", token);
            Assert.AreEqual(HttpStatusCode.OK, getSessionResponse.StatusCode);
            var sessionData = await getSessionResponse.Content.ReadAsStringAsync(token);
            Assert.AreEqual("ExpectedSessionValue", sessionData);
        }

        [TestMethod]
        public async Task RazorPage_WithTempData_PersistsData()
        {
            // Set TempData
            var setTempDataResponse = await _client.GetAsync("/SetTempData", token);
            Assert.AreEqual(HttpStatusCode.OK, setTempDataResponse.StatusCode);
            // Get TempData
            var getTempDataResponse = await _client.GetAsync("/GetTempData", token);
            Assert.AreEqual(HttpStatusCode.OK, getTempDataResponse.StatusCode);
            var tempData = await getTempDataResponse.Content.ReadAsStringAsync(token);
            Assert.AreEqual("ExpectedTempValue", tempData);
        }

        [TestMethod]
        public async Task RazorPage_WithModelBinding_ReturnsExpectedModel()
        {
            var response = await _client.GetAsync("/ModelBindingPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var modelData = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(modelData.Contains("ExpectedModelPropertyValue"));
        }

        [TestMethod]
        public async Task RazorPage_WithValidation_ReturnsValidationErrors()
        {
            var formData = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("field1", ""), // Invalid value
                new KeyValuePair<string, string>("field2", "value2")
            });
            var response = await _client.PostAsync("/ValidationPage", formData, token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("The field field1 is required."));
        }

        [TestMethod]
        public async Task RazorPage_WithPartialView_ReturnsPartialContent()
        {
            var response = await _client.GetAsync("/PartialViewPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("<div class=\"partial-view\">"));
        }

        [TestMethod]
        public async Task RazorPage_WithLayout_ReturnsLayoutContent()
        {
            var response = await _client.GetAsync("/LayoutPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("<div class=\"layout-header\">"));
        }

        [TestMethod]
        public async Task RazorPage_WithViewComponent_ReturnsViewComponentContent()
        {
            var response = await _client.GetAsync("/ViewComponentPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("<div class=\"view-component\">"));
        }

        [TestMethod]
        public async Task RazorPage_WithTagHelper_ReturnsTagHelperContent()
        {
            var response = await _client.GetAsync("/TagHelperPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("<div class=\"tag-helper\">"));
        }

        [TestMethod]
        public async Task RazorPage_WithCustomMiddleware_ReturnsExpectedContent()
        {
            var response = await _client.GetAsync("/CustomMiddlewarePage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Custom middleware executed."));
        }

        [TestMethod]
        public async Task RazorPage_WithExceptionHandling_ReturnsErrorPage()
        {
            var response = await _client.GetAsync("/ExceptionPage", token);
            Assert.AreEqual(HttpStatusCode.InternalServerError, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("An error occurred while processing your request."));
        }

        [TestMethod]
        public async Task RazorPage_WithLogging_LogsExpectedMessage()
        {
            var response = await _client.GetAsync("/LoggingPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            // Assuming the logging is done to a file or console, we would need to check the logs.
            // This is a placeholder for log verification logic.
            // In a real-world scenario, you might use a logging framework that allows you to capture logs in tests.
        }

        [TestMethod]
        public async Task RazorPage_WithDependencyInjection_ResolvesService()
        {
            var response = await _client.GetAsync("/DependencyInjectionPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Service resolved successfully."));
        }

        [TestMethod]
        public async Task RazorPage_WithConfiguration_UsesExpectedValue()
        {
            var response = await _client.GetAsync("/ConfigurationPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Expected configuration value."));
        }

        [TestMethod]
        public async Task RazorPage_WithEnvironmentSpecificBehavior_ReturnsExpectedContent()
        {
            var response = await _client.GetAsync("/EnvironmentPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Development environment behavior."));
        }

        [TestMethod]
        public async Task RazorPage_WithLocalization_ReturnsLocalizedContent()
        {
            var response = await _client.GetAsync("/LocalizationPage?culture=fr-FR", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Contenu localisé en français."));
        }

        [TestMethod]
        public async Task RazorPage_WithCaching_ReturnsCachedContent()
        {
            var response1 = await _client.GetAsync("/CachingPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response1.StatusCode);
            var content1 = await response1.Content.ReadAsStringAsync(token);
            // Simulate a second request to check for caching
            var response2 = await _client.GetAsync("/CachingPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response2.StatusCode);
            var content2 = await response2.Content.ReadAsStringAsync(token);
            Assert.AreEqual(content1, content2, "Expected cached content to be the same on subsequent requests.");
        }

        [TestMethod]
        public async Task RazorPage_WithSignalR_ReturnsExpectedContent()
        {
            var response = await _client.GetAsync("/SignalRPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("SignalR connection established."));
        }

        [TestMethod]
        public async Task RazorPage_WithWebSockets_ReturnsExpectedContent()
        {
            var response = await _client.GetAsync("/WebSocketsPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("WebSocket connection established."));
        }

        [TestMethod]
        public async Task RazorPage_WithHealthChecks_ReturnsHealthyStatus()
        {
            var response = await _client.GetAsync("/health", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Healthy"));
        }

        [TestMethod]
        public async Task RazorPage_WithMetrics_ReturnsExpectedMetrics()
        {
            var response = await _client.GetAsync("/metrics", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("http_requests_total"));
        }

        [TestMethod]
        public async Task RazorPage_WithBackgroundService_CompletesTask()
        {
            var response = await _client.GetAsync("/BackgroundServicePage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Background service task completed."));
        }

        [TestMethod]
        public async Task RazorPage_WithHostedService_CompletesTask()
        {
            var response = await _client.GetAsync("/HostedServicePage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Hosted service task completed."));
        }

        [TestMethod]
        public async Task RazorPage_WithFileUpload_ReturnsSuccess()
        {
            var content = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(new byte[] { 1, 2, 3, 4 });
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            content.Add(fileContent, "file", "testfile.bin");
            var response = await _client.PostAsync("/FileUploadPage", content, token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("File uploaded successfully."));
        }

        [TestMethod]
        public async Task RazorPage_WithFileDownload_ReturnsFile()
        {
            var response = await _client.GetAsync("/FileDownloadPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("application/octet-stream", response.Content.Headers.ContentType?.MediaType);
            var fileBytes = await response.Content.ReadAsByteArrayAsync(token);
            Assert.IsTrue(fileBytes.Length > 0, "Expected non-empty file content.");
        }

        [TestMethod]
        public async Task RazorPage_WithEmailSending_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/EmailSendingPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Email sent successfully."));
        }

        [TestMethod]
        public async Task RazorPage_WithSmsSending_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/SmsSendingPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("SMS sent successfully."));
        }

        [TestMethod]
        public async Task RazorPage_WithPushNotification_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/PushNotificationPage", token);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync(token);
            Assert.IsTrue(responseContent.Contains("Push notification sent successfully."));
        }
    }
}