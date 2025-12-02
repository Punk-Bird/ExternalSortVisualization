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
        public string DetailedExplanation { get; set; }
        public ComparisonInfo CurrentComparison { get; set; } // Информация о текущем сравнении

        public SortStep()
        {
            Files = new List<FileState>();
            MemoryBuffer = new List<int>();
        }
    }

    public class ComparisonInfo
    {
        public string File1Name { get; set; }
        public int File1Index { get; set; }
        public int File1Value { get; set; }

        public string File2Name { get; set; }
        public int File2Index { get; set; }
        public int File2Value { get; set; }

        public string Result { get; set; } // Результат сравнения
    }
}