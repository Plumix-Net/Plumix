namespace Plumix.Material;

// Dart parity source: dart-sdk/lib/internal/sort.dart

/// Dart's `List.sort`: an insertion sort for short lists, else a dual-pivot quicksort.
///
/// Neither is stable, so where the order of equal elements shows in the result (the corners [Morph] pairs), only the
/// same algorithm gives the same result as Flutter.
internal static class DartListSort
{
    // When a list has less than [InsertionSortThreshold] elements it will be sorted by an insertion sort.
    private const int InsertionSortThreshold = 32;

    /// Sorts all elements of the given list [a] according to the given [compare] function.
    public static void Sort<T>(List<T> a, Comparison<T> compare) => DoSort(a, 0, a.Count - 1, compare);

    /// Sorts the list in the interval [left] to [right] (both inclusive).
    private static void DoSort<T>(List<T> a, int left, int right, Comparison<T> compare)
    {
        if (right - left <= InsertionSortThreshold)
        {
            InsertionSort(a, left, right, compare);
        }
        else
        {
            DualPivotQuicksort(a, left, right, compare);
        }
    }

    private static void InsertionSort<T>(List<T> a, int left, int right, Comparison<T> compare)
    {
        for (int i = left + 1; i <= right; i++)
        {
            T el = a[i];
            int j = i;
            while (j > left && compare(a[j - 1], el) > 0)
            {
                a[j] = a[j - 1];
                j--;
            }

            a[j] = el;
        }
    }

    private static void DualPivotQuicksort<T>(List<T> a, int left, int right, Comparison<T> compare)
    {
        // Compute the two pivots by looking at 5 elements.
        int sixth = (right - left + 1) / 6;
        int index1 = left + sixth;
        int index5 = right - sixth;
        int index3 = (left + right) / 2; // The midpoint.
        int index2 = index3 - sixth;
        int index4 = index3 + sixth;

        T el1 = a[index1];
        T el2 = a[index2];
        T el3 = a[index3];
        T el4 = a[index4];
        T el5 = a[index5];

        // Sort the selected 5 elements using a sorting network.
        Order(ref el1, ref el2);
        Order(ref el4, ref el5);
        Order(ref el1, ref el3);
        Order(ref el2, ref el3);
        Order(ref el1, ref el4);
        Order(ref el3, ref el4);
        Order(ref el2, ref el5);
        Order(ref el2, ref el3);
        Order(ref el4, ref el5);

        T pivot1 = el2;
        T pivot2 = el4;

        // el2 and el4 have been saved in the pivot variables. They will be written back, once the partitioning is
        // finished.
        a[index1] = el1;
        a[index3] = el3;
        a[index5] = el5;

        a[index2] = a[left];
        a[index4] = a[right];

        int less = left + 1; // First element in the middle partition.
        int great = right - 1; // Last element in the middle partition.

        bool pivotsAreEqual = compare(pivot1, pivot2) == 0;
        if (pivotsAreEqual)
        {
            // Degenerated case where the partitioning becomes a Dutch national flag problem.
            //
            // [ |  < pivot  | == pivot | unpartitioned | > pivot  | ]
            //  ^             ^          ^             ^            ^
            // left         less         k           great         right
            //
            // a[left] and a[right] are undefined and are filled after the partitioning.
            for (int k = less; k <= great; k++)
            {
                T ak = a[k];
                int comp = compare(ak, pivot1);
                if (comp == 0)
                {
                    continue;
                }

                if (comp < 0)
                {
                    if (k != less)
                    {
                        a[k] = a[less];
                        a[less] = ak;
                    }

                    less++;
                    continue;
                }

                // Find the first element <= pivot in the range [k - 1, great] and put [ak] there. Such an element must
                // exist: when k == less, el3 (equal to pivot) lies in the interval, otherwise a[k - 1] == pivot.
                while ((comp = compare(a[great], pivot1)) > 0)
                {
                    great--;
                }

                if (comp < 0)
                {
                    // Triple exchange.
                    a[k] = a[less];
                    a[less++] = a[great];
                    a[great--] = ak;
                }
                else
                {
                    // Note: if great < k then we will exit the outer loop.
                    a[k] = a[great];
                    a[great--] = ak;
                }
            }
        }
        else
        {
            // We partition the list into three parts:
            //  1. < pivot1
            //  2. >= pivot1 && <= pivot2
            //  3. > pivot2
            //
            // During the loop we have:
            // [ | < pivot1 | >= pivot1 && <= pivot2 | unpartitioned  | > pivot2  | ]
            //  ^            ^                        ^              ^             ^
            // left         less                     k              great        right
            //
            // a[left] and a[right] are undefined and are filled after the partitioning.
            for (int k = less; k <= great; k++)
            {
                T ak = a[k];
                if (compare(ak, pivot1) < 0)
                {
                    if (k != less)
                    {
                        a[k] = a[less];
                        a[less] = ak;
                    }

                    less++;
                }
                else if (compare(ak, pivot2) > 0)
                {
                    while (true)
                    {
                        if (compare(a[great], pivot2) > 0)
                        {
                            great--;
                            if (great < k)
                            {
                                break;
                            }

                            continue;
                        }

                        ExchangeFromGreat(k, ak);
                        break;
                    }
                }
            }
        }

        // Move pivots into their final positions.
        // We shrunk the list from both sides (a[left] and a[right] have meaningless values in them) and now we move
        // elements from the first and third partition into these locations so that we can store the pivots.
        a[left] = a[less - 1];
        a[less - 1] = pivot1;
        a[right] = a[great + 1];
        a[great + 1] = pivot2;

        // The list is now partitioned into three partitions:
        // [ < pivot1   | >= pivot1 && <= pivot2   |  > pivot2   ]
        //  ^            ^                        ^             ^
        // left         less                     great        right

        // Recursive descent. (Don't include the pivot values.)
        DoSort(a, left, less - 2, compare);
        DoSort(a, great + 2, right, compare);

        if (pivotsAreEqual)
        {
            // All elements in the second partition are equal to the pivot. No need to sort them.
            return;
        }

        // In theory it should be enough to call DoSort recursively on the second partition. The Android source however
        // removes the pivot elements from the recursive call if the second partition is too large (more than 2/3 of the
        // list).
        if (less < index1 && great > index5)
        {
            while (compare(a[less], pivot1) == 0)
            {
                less++;
            }

            while (compare(a[great], pivot2) == 0)
            {
                great--;
            }

            // We partition the list into three parts:
            //  1. == pivot1
            //  2. > pivot1 && < pivot2
            //  3. == pivot2
            for (int k = less; k <= great; k++)
            {
                T ak = a[k];
                if (compare(ak, pivot1) == 0)
                {
                    if (k != less)
                    {
                        a[k] = a[less];
                        a[less] = ak;
                    }

                    less++;
                }
                else if (compare(ak, pivot2) == 0)
                {
                    while (true)
                    {
                        if (compare(a[great], pivot2) == 0)
                        {
                            great--;
                            if (great < k)
                            {
                                break;
                            }

                            continue;
                        }

                        ExchangeFromGreat(k, ak);
                        break;
                    }
                }
            }
        }

        // Sort the second partition using recursive descent.
        DoSort(a, less, great, compare);

        void Order(ref T x, ref T y)
        {
            if (compare(x, y) > 0)
            {
                (x, y) = (y, x);
            }
        }

        void ExchangeFromGreat(int k, T ak)
        {
            if (compare(a[great], pivot1) < 0)
            {
                // Triple exchange.
                a[k] = a[less];
                a[less++] = a[great];
                a[great--] = ak;
            }
            else
            {
                a[k] = a[great];
                a[great--] = ak;
            }
        }
    }
}
