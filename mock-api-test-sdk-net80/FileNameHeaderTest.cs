using Smartsheet.Api;

namespace mock_api_test_sdk_net80
{
    /// <summary>
    /// Tests that the name of an uploaded file is URL-encoded in the Content-Disposition header.
    /// </summary>
    [TestClass]
    public class FileNameHeaderTest
    {
        private const long SHEET_ID = 1;
        private const long PARENT_ID = 2;
        private const long COLUMN_ID = 3;
        private const string FILE_TYPE = "image/png";

        private string folder = "";

        [TestInitialize]
        public void CreateFolder()
        {
            folder = Directory.CreateTempSubdirectory().FullName;
        }

        [TestCleanup]
        public void DeleteFolder()
        {
            Directory.Delete(folder, true);
        }

        [TestMethod]
        [DataRow("notes.png", "notes.png")]
        [DataRow("my notes.png", "my%20notes.png")]
        [DataRow("Übersicht.png", "%C3%9Cbersicht.png")]
        [DataRow("日本.png", "%E6%97%A5%E6%9C%AC.png")]
        public async Task AttachFileToSheet(string fileName, string expected)
        {
            await AssertFileName("/attachments/attach-file-to-sheet/all-response-body-properties", fileName, expected,
                (client, file) => client.SheetResources.AttachmentResources.AttachFile(SHEET_ID, file, FILE_TYPE));
        }

        [TestMethod]
        public async Task AttachFileToRow()
        {
            await AssertFileName("/attachments/attach-file-to-row/all-response-body-properties", "Übersicht.png", "%C3%9Cbersicht.png",
                (client, file) => client.SheetResources.RowResources.AttachmentResources.AttachFile(SHEET_ID, PARENT_ID, file, FILE_TYPE));
        }

        [TestMethod]
        public async Task AttachFileToComment()
        {
            await AssertFileName("/attachments/attach-file-to-comment/all-response-body-properties", "Übersicht.png", "%C3%9Cbersicht.png",
                (client, file) => client.SheetResources.CommentResources.AttachmentResources.AttachFile(SHEET_ID, PARENT_ID, file, FILE_TYPE));
        }

        [TestMethod]
        public async Task AttachNewVersion()
        {
            await AssertFileName("/attachments/attach-new-version/all-response-body-properties", "Übersicht.png", "%C3%9Cbersicht.png",
                (client, file) => client.SheetResources.AttachmentResources.VersioningResources.AttachNewVersion(SHEET_ID, PARENT_ID, file, FILE_TYPE));
        }

        [TestMethod]
        public async Task AddImageToCell()
        {
            await AssertFileName("/cell-images/add-image-to-cell/all-response-body-properties", "Übersicht.png", "%C3%9Cbersicht.png",
                (client, file) => client.SheetResources.RowResources.CellResources.AddImageToCell(SHEET_ID, PARENT_ID, COLUMN_ID, file, FILE_TYPE));
        }

        [TestMethod]
        public async Task AddProfileImage()
        {
            await AssertFileName("/users/add-profile-image/all-response-body-properties", "Übersicht.png", "%C3%9Cbersicht.png",
                (client, file) => client.UserResources.AddProfileImage(PARENT_ID, file, FILE_TYPE));
        }

        private async Task AssertFileName(string testName, string fileName, string expected, Action<SmartsheetClient, string> upload)
        {
            string file = Path.Combine(folder, fileName);
            File.WriteAllText(file, "test");
            string requestId = Guid.NewGuid().ToString();

            upload(HelperFunctions.SetupClient(testName, requestId), file);

            var request = await new WiremockHelper().FindWiremockRequestAsync(requestId);
            Assert.AreEqual($"attachment; filename=\"{expected}\"", request.Headers?["Content-Disposition"]?.ToString());
        }
    }
}
