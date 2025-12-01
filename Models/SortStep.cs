using System.Collections.Generic;

namespace ExternalSortVisualization
{
    public class SortStep
    {
        public int StepNumber { get; set; }
        public string Description { get; set; }
        public List<FileState> Files { get; set; }
        public List<int> MemoryBuffer { get; set; }
        public string CurrentOperation { get; set; }
        public string DetailedExplanation { get; set; } // Добавляем подробное объяснение

        public SortStep()
        {
            Files = new List<FileState>();
            MemoryBuffer = new List<int>();
        }
    }
}