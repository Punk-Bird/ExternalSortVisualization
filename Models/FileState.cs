using System.Collections.Generic;

namespace ExternalSortVisualization
{
    public class FileState
    {
        public string FileName { get; set; }
        public List<int> Data { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
        public int HighlightedIndex { get; set; } = -1; // Индекс выделяемого элемента
        public bool ShowPointer { get; set; } // Показывать ли указатель
        public string PointerLabel { get; set; } // Метка для указателя

        public FileState()
        {
            Data = new List<int>();
        }
    }
}