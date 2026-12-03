public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    // Problem 1
    public void Insert(int value)
    {
        // If I've already got this value, there's nothing to do. Skipping it keeps the tree a set.
        if (value == Data)
            return;

        if (value < Data)
        {
            // Smaller values belong on the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Anything bigger goes to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    // Problem 2
    public bool Contains(int value)
    {
        // Found it!
        if (value == Data)
            return true;

        // Otherwise I only need to look down the side where the value would live.
        if (value < Data)
            return Left is not null && Left.Contains(value);

        return Right is not null && Right.Contains(value);
    }

    // Problem 4
    public int GetHeight()
    {
        // I count as 1, plus whichever of my subtrees is taller.
        // A missing child has a height of 0.
        int leftHeight = Left?.GetHeight() ?? 0;
        int rightHeight = Right?.GetHeight() ?? 0;

        return 1 + Math.Max(leftHeight, rightHeight);
    }
}