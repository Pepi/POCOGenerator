using System.IO;

namespace POCOGeneratorUI.Extensions
{
    public static class FileExt
    {
        public static void WriteAllTextChecked(string path, string contents)
        {
            var newPath = path;

            var index = 0;
            while (File.Exists(newPath))
            {
                newPath = $"{path}_{++index}";
            }

            File.WriteAllText(path, contents);
        }

    }


}