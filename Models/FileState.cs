using System.Collections.Generic;

namespace ExternalSortVisualization
{
    public class FileState
    {
        public string FileName { get; set; }
        public List<int> Data { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }

        public FileState()
        {
            Data = new List<int>();
        }
    }
}