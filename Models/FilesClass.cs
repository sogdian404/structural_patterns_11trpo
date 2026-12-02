using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace structural_patterns_11trpo.Models
{
    public class FilesClass : IFileSystemItem
    {

        public string Name { get ; }
        public string FullPath { get ; }
        public long CalculateSize()
        {
            return new FileInfo(FullPath).Length;
        }
        public FilesClass(string path)
        {
            FileInfo fileInfo = new FileInfo(path);
            FullPath = path;
            Name = fileInfo.Name;
        }
    
    }
}
