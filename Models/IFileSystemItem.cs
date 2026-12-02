using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace structural_patterns_11trpo.Models
{
    public interface IFileSystemItem
    {
        string Name { get;}
        string FullPath { get; }
        long CalculateSize();
    }
}
