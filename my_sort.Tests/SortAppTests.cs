using System.IO;
using Xunit;
using my_sort;

namespace my_sort.Tests
{
    public class SortAppTests
    {
        private SortApp CreateApp(string input, out StringWriter outWriter, out StringWriter errWriter)
        {
            var inReader = new StringReader(input);
            outWriter = new StringWriter();
            errWriter = new StringWriter();
            return new SortApp(inReader, outWriter, errWriter);
        }

        [Fact]
        public void Test_NoArguments_EmptyStdin_Returns0()
        {
            var app = CreateApp("", out var outW, out var errW);
            
            int exitCode = app.Run(new string[0]);
            
            Assert.Equal(0, exitCode);
            Assert.Equal("", outW.ToString());
            Assert.Equal("", errW.ToString());
        }

        [Fact]
        public void Test_ExitCode1_FileNotFound()
        {
            var app = CreateApp("", out var outW, out var errW);

            int exitCode = app.Run(new[] { "non_existent_file.txt" });
            
            Assert.Equal(1, exitCode);
            Assert.Contains("No such file or directory", errW.ToString());
        }

        [Fact]
        public void Test_ExitCode2_InvalidArgument()
        {
            var app = CreateApp("", out var outW, out var errW);
            
            int exitCode = app.Run(new[] { "-z" });
            
            Assert.Equal(2, exitCode);
            Assert.Contains("invalid option", errW.ToString());
        }

        [Fact]
        public void Test_SortFromStdin_Normal()
        {
            string input = "c\na\nb\n";
            var app = CreateApp(input, out var outW, out var errW);
            
            int exitCode = app.Run(new string[0]);
            
            Assert.Equal(0, exitCode);
            Assert.Equal($"a{System.Environment.NewLine}b{System.Environment.NewLine}c{System.Environment.NewLine}", outW.ToString());
        }

        [Fact]
        public void Test_ReverseSortOption()
        {
            string input = "a\nc\nb\n";
            var app = CreateApp(input, out var outW, out var errW);
            
            int exitCode = app.Run(new[] { "-r" });
            
            Assert.Equal(0, exitCode);
            Assert.Equal($"c{System.Environment.NewLine}b{System.Environment.NewLine}a{System.Environment.NewLine}", outW.ToString());
        }

        [Fact]
        public void Test_UniqueSortOption()
        {
            string input = "a\nb\na\n";
            var app = CreateApp(input, out var outW, out var errW);
            
            int exitCode = app.Run(new[] { "-u" });
            
            Assert.Equal(0, exitCode);
            Assert.Equal($"a{System.Environment.NewLine}b{System.Environment.NewLine}", outW.ToString());
        }

        [Fact]
        public void Test_IgnoreCaseOption()
        {
            string input = "B\na\nC\n";
            var app = CreateApp(input, out var outW, out var errW);
            
            int exitCode = app.Run(new[] { "-f" });
            
            Assert.Equal(0, exitCode);
            Assert.Equal($"a{System.Environment.NewLine}B{System.Environment.NewLine}C{System.Environment.NewLine}", outW.ToString());
        }
        
        [Fact]
        public void Test_CombinedOptions_ReverseUnique()
        {
            string input = "a\nb\na\nc\n";
            var app = CreateApp(input, out var outW, out var errW);
            
            int exitCode = app.Run(new[] { "-ru" }); 
            
            Assert.Equal(0, exitCode);
            Assert.Equal($"c{System.Environment.NewLine}b{System.Environment.NewLine}a{System.Environment.NewLine}", outW.ToString());
        }
    }
}