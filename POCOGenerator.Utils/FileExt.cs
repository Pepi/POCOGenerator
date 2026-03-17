using System.IO;
using System;

namespace POCOGenerator.Utils
{

    public class FileWriter
    {
        public void WriteToFileIfMatch(string filePath, string content)
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, content);
                return;
            }

            var fileLines = File.ReadAllLines(filePath);
            var fileContent = string.Join("\n", fileLines);
            var filteredFileContent = FilterContent(fileContent);
            var filteredInputContent = FilterContent(content);

            if (string.CompareOrdinal(filteredFileContent, filteredInputContent) != 0)
            {
                File.WriteAllText(filePath, content);
            }
        }

        private string FilterContent(string content)
        {
            var lines = content.Split(new[] { "\n", "\r\n" }, StringSplitOptions.None);
            var filteredContent = string.Join("\n", Array.FindAll(lines, line => !line.TrimStart().StartsWith("//")));
            return filteredContent;
        }
    }


    public static class FileExt
    {
        public static void WriteAllTextChecked(string path, string contents)
        {
            var fw = new FileWriter();

            fw.WriteToFileIfMatch(path, contents);
        }


        //public static void WriteAllTextChecked(string path, string contents)
        //{
        //    var newPath = path;

        //    var index = 0;
        //    while (File.Exists(newPath))
        //    {
        //        newPath = $"{path}_{++index}";
        //    }

        //    File.WriteAllText(path, contents);
        //}

    }


}