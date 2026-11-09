using System;

namespace Solution.ObjectSorter
{
    public class Sorter {
        public static ISortable[] SortItems(ISortable[] hasil)
        {
            int n = hasil.Length;

            for (int i=0; i < n-1; i++)
            {
                for (int j=0; j < n-i-1; j++)
                {
                    if (hasil[j].Compare(hasil[j + 1]) > 0)
                    {
                        ISortable temp = hasil[j];
                        hasil[j] = hasil[j+1];
                        hasil[j+1] = temp;
                    }
                }
            }
            return hasil;
        }
    }
}