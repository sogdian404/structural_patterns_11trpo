using structural_patterns_11trpo.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace structural_patterns_11trpo.Services
{
    public class DirectoryScanFacade
    {
        public DirectoriesClass Scan(string path, int maxSteps)
        {
            if (!Directory.Exists(path))
            {
                throw new ArgumentException("Такой путь не существует.");
            }
            if (maxSteps < 0)
            {
                throw new ArgumentException("Недопустимое значение глубины.");
            }
            return ScanDirectory(path, maxSteps);
        }

        private DirectoriesClass ScanDirectory(string path, int maxSteps)
        {
            var dir = new DirectoriesClass(path);

            var files = Directory.GetFiles(path);

            foreach (var file in files)
            {
                dir.AddChild(new FilesClass(file));
            }
            if (maxSteps <= 0)
            {
                return dir;
            }
            var childDirs = Directory.GetDirectories(path);
            foreach (var directory in childDirs)
            {
                dir.AddChild(ScanDirectory(directory, maxSteps - 1));
            }
            return dir;
        }
    }
}
