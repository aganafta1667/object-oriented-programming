using System;

namespace Solution.ObjectSorter
{
    public interface ISortable
    {
        int Compare(ISortable other);
    }
}