using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace my_sort
{
    public class SortApp
    {
        private readonly TextReader _in;
        private readonly TextWriter _out;
        private readonly TextWriter _err;

        public SortApp(TextReader @in, TextWriter @out, TextWriter err)
        {
            _in = @in;
            _out = @out;
            _err = err;
        }

        public int Run(string[] args)
        {
            bool reverse = false;
            bool ignoreCase = false;
            bool unique = false;
            List<string> files = new List<string>();

            foreach (var arg in args)
            {
                if (arg.StartsWith("-") && arg.Length > 1)
                {
                    foreach (char c in arg.Substring(1))
                    {
                        if (c == 'r') reverse = true;
                        else if (c == 'f') ignoreCase = true;
                        else if (c == 'u') unique = true;
                        else
                        {
                            _err.WriteLine($"my_sort: invalid option -- '{c}'");
                            return 2; 
                        }
                    }
                }
                else
                {
                    files.Add(arg);
                }
            }

            List<string> lines = new List<string>();
            int exitCode = 0;

            if (files.Count == 0)
            {
                string? line;
                while ((line = _in.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }
            else
            {
                foreach (var file in files)
                {
                    try
                    {
                        lines.AddRange(File.ReadAllLines(file));
                    }
                    catch (Exception)
                    {
                        _err.WriteLine($"my_sort: cannot read '{file}': No such file or directory");
                        exitCode = 1; 
                    }
                }
            }

            var comparer = ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
            IEnumerable<string> query = lines;

            if (reverse)
                query = query.OrderByDescending(x => x, comparer);
            else
                query = query.OrderBy(x => x, comparer);

            if (unique)
                query = query.Distinct(comparer); 

            // 4. Вивід результату
            foreach (var line in query)
            {
                _out.WriteLine(line);
            }

            return exitCode;
        }
    }
}