using FluentAssertions;
using NLog;
using System.Reflection;
using FileEntity = Task1.SourceCode.File;

namespace Task1.SourceCode.Tests
{
    [TestFixture]
    public class FileTests
    {
        private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

        [TestCase("12345", 5.0, TestName = "Content length 5 should return size 5.0")]
        [TestCase("abcdefgh", 8.0, TestName = "Content length 8 should return size 8.0")]
        public void GetSize_ShouldReturnContentLength(string content, double expectedSize)
        {
            var file = new FileEntity("test.txt", content);
            var size = file.GetSize();

            Logger.Info("Expected size: {Expected}, actual: {Size}", expectedSize, size);
            size.Should().Be(expectedSize);
        }

        [Test]
        public void Extension_ShouldBeParsedByDot_NotByLiteralBackslashDot()
        {
            var file = new FileEntity("archive.backup.tar.gz", "x");
            var field = typeof(FileEntity).GetField("_extension", BindingFlags.Instance | BindingFlags.NonPublic);
            field.Should().NotBeNull();

            var actualExtension = (string)field!.GetValue(file)!;

            Logger.Info("Parsed extension: {Ext}", actualExtension);
            actualExtension.Should().Be("gz", "extension should be text after last '.'");
        }

        [Test]
        public void GetFileName_ReturnsExactlyProvidedName()
        {
            const string name = "report.v1.final.txt";
            var file = new FileEntity(name, "content");

            file.GetFileName().Should().Be(name);
        }
    }
}
