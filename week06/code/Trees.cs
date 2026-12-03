public static class Trees
{
    /// <summary>
    /// Given a sorted list, create a balanced BST by repeatedly inserting the middle value.
    /// </summary>
    public static BinarySearchTree CreateTreeFromSortedList(int[] sortedNumbers)
    {
        var bst = new BinarySearchTree(); // Create an empty BST to start with 
        InsertMiddle(sortedNumbers, 0, sortedNumbers.Length - 1, bst);
        return bst;
    }

    // Problem 5
    private static void InsertMiddle(int[] sortedNumbers, int first, int last, BinarySearchTree bst)
    {
        // Base case: the range is empty, so there's nothing left to insert.
        // (This also covers an empty array, where last is -1.)
        if (first > last)
            return;

        // Grab the middle of my current range and add it first.
        int middle = (first + last) / 2;
        bst.Insert(sortedNumbers[middle]);

        // Then handle everything to the left of the middle, and then everything to the right.
        // I'm passing indices instead of slicing, so no new lists get created.
        InsertMiddle(sortedNumbers, first, middle - 1, bst);
        InsertMiddle(sortedNumbers, middle + 1, last, bst);
    }
}