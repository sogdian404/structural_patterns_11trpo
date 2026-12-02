using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace structural_patterns_11trpo.Models
{
    public class FilesList
    {
        public string Name { get; set; }
        public long Size { get; set; }
        public int Index { get; set; }
        public bool IsDirectory { get; set; }

        public FilesList(string name, long size, int index, bool isDirectory)
        {
            Name = name;
            Size = size/1000; // Convert size to KB
            Index = index;
            IsDirectory = isDirectory;
        }
    }
}
