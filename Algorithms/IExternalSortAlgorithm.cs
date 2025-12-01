using System.Collections.Generic;

namespace ExternalSortVisualization.Algorithms
{
    public interface IExternalSortAlgorithm
    {
        List<SortStep> Sort(List<int> data);
        string GetDescription();
    }
}