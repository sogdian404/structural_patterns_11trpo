using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace structural_patterns_11trpo.Models
{
    public class DirectoriesClass : IFileSystemItem
    {
        public string Name { get ; }
        public string FullPath { get;}

        private readonly List<IFileSystemItem> _children = new();
        public void AddChild(IFileSystemItem child)
        {
            _children.Add(child);
        }
        public void RemoveChild(IFileSystemItem child)
        {
            _children.Remove(child);
        }
        public List<IFileSystemItem> GetChildren()
        {
            return _children;
        }
        public void ClearChildren()
        {
            _children.Clear();
        }
        public long CalculateSize()
        {
            return _children.Sum(child => child.CalculateSize());
        }
        public DirectoriesClass(string path)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(path);
            FullPath = path;
            Name = directoryInfo.Name;
        }
    }
}
