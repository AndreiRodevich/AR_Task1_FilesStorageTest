using System;
using System.Linq;
using FluentAssertions;
using NLog;
using NUnit.Framework;
using Task1.SourceCode.exception;
using FileEntity = Task1.SourceCode.File;

namespace Task1.SourceCode.Tests
{
    [TestFixture]
    public class FileStorageTests
    {
        private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

        private static FileEntity MakeFile(string name, int logicalSize)
        {
            var content = new string('x', logicalSize);
            return new FileEntity(name, content);
        }

        [Test]
        public void Ctor_WithSize_ShouldSetAvailableExactly_ToPassedValue()
        {
            var storage = new FileStorage(10);

            var big = MakeFile("too-big.bin", 100);
            var result = storage.Write(big);

            Logger.Info("Ctor(size=10) large write result: {Result}", result);
            result.Should().BeFalse("available should be exactly the passed size, not default + size");
        }

        [Test]
        public void IsExists_ShouldRequireExactName_NotPartialContainment()
        {
            var storage = new FileStorage();
            storage.Write(MakeFile("report.txt", 5)).Should().BeTrue();

            storage.IsExists("rep").Should().BeFalse("partial match must not count as existence");
            storage.IsExists("report.txt").Should().BeTrue();
        }

        [Test]
        public void Write_ShouldAllowFileEqualToRemainingSpace()
        {
            var storage = new FileStorage();

            var exact = MakeFile("fills-all.bin", 100);
            var result = storage.Write(exact);

            Logger.Info("Write equal-to-remaining result: {Result}", result);
            result.Should().BeTrue("file exactly equal to remaining capacity should be accepted (<=)");
        }

        [Test]
        public void Delete_ShouldRestoreFreedSpace()
        {
            var storage = new FileStorage();
            storage.Write(MakeFile("a.bin", 70)).Should().BeTrue();

            storage.Delete("a.bin").Should().BeTrue();

            var result = storage.Write(MakeFile("a2.bin", 70));
            Logger.Info("Write after delete (expect restored space) result: {Result}", result);

            result.Should().BeTrue("deleting should restore freed size to available capacity");
        }

        [Test]
        public void GetFiles_ShouldReturnCopy_NotLiveList()
        {
            var storage = new FileStorage();
            storage.Write(MakeFile("keep.txt", 5)).Should().BeTrue();

            var list = storage.GetFiles();
            list.Clear(); // should not affect internal state

            storage.IsExists("keep.txt").Should().BeTrue("external mutation must not affect storage");
            storage.GetFiles().Should().ContainSingle(f => f.GetFileName() == "keep.txt");
        }

        [Test]
        public void Write_NullFile_ShouldThrowArgumentNullException()
        {
            var storage = new FileStorage();
            Action act = () => storage.Write(null);

            act.Should().Throw<ArgumentNullException>("API should validate inputs and throw for null");
        }

        [Test]
        public void Write_ShouldThrow_WhenFileNameAlreadyExists_ExactOnly()
        {
            var storage = new FileStorage();
            storage.Write(MakeFile("dup.txt", 5)).Should().BeTrue();

            Action exact = () => storage.Write(MakeFile("dup.txt", 1));
            exact.Should().Throw<FileNameAlreadyExistsException>();

            Action partial = () => storage.Write(MakeFile("du", 1));
            partial.Should().NotThrow("partial names are not duplicates");
        }

        [Test]
        public void Write_Succeeds_WhenNameUnique_AndSizeLessThanAvailable()
        {
            var storage = new FileStorage();

            var file = MakeFile("unique.txt", 5);
            var result = storage.Write(file);

            result.Should().BeTrue();
            storage.GetFiles().Select(f => f.GetFileName()).Should().Contain("unique.txt");
        }

        [Test]
        public void Delete_ReturnsTrue_WhenExactMatchExists()
        {
            var storage = new FileStorage();
            storage.Write(MakeFile("remove.txt", 2)).Should().BeTrue();

            var deleted = storage.Delete("remove.txt");

            deleted.Should().BeTrue();
            storage.GetFile("remove.txt").Should().BeNull();
            storage.IsExists("remove.txt").Should().BeFalse();
        }

        [Test]
        public void Ctor_ShouldThrowArgumentException_WhenSizeIsZeroOrNegative()
        {
            Action zeroSize = () => new FileStorage(0);
            zeroSize.Should().Throw<ArgumentException>("Storage size must be positive");

            Action negativeSize = () => new FileStorage(-10);
            negativeSize.Should().Throw<ArgumentException>("Storage size must be positive");
        }

        [Test]
        public void Delete_ShouldReturnFalse_WhenFileDoesNotExist()
        {
            var storage = new FileStorage();
            var result = storage.Delete("nonexistent.file");

            result.Should().BeFalse("deleting a file that does not exist should return false");
        }
    }
}
