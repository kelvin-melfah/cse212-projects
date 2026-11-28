using System.Collections;

public static class Recursion
{
    /// <summary>
    /// Problem 1: sum of 1^2 + 2^2 + ... + n^2, using recursion (no loops).
    /// </summary>
    public static int SumSquaresRecursive(int n)
    {
        // If n is zero or negative there's nothing left to add, so we stop here.
        // This is also what keeps the recursion from running forever.
        if (n <= 0)
            return 0;

        // Think of it as "n squared, plus the answer for everything smaller."
        // Each call hands a slightly smaller problem (n - 1) to the next call,
        // so we're guaranteed to walk down to the base case above.
        return n * n + SumSquaresRecursive(n - 1);
    }

    /// <summary>
    /// Problem 2: add every permutation of length 'size' from 'letters' to results.
    /// </summary>
    public static void PermutationsChoose(List<string> results, string letters, int size, string word = "")
    {
        // Once the word we've been building reaches the target length, it's a
        // finished permutation. Save it and stop going deeper on this branch.
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }

        // Try each remaining letter as the next character. After picking one, I
        // remove it from the pool we pass down, which is what guarantees a letter
        // never gets used twice in the same word. Since the letters are unique,
        // we don't have to worry about duplicate permutations.
        for (int i = 0; i < letters.Length; i++)
        {
            string remaining = letters.Remove(i, 1);
            PermutationsChoose(results, remaining, size, word + letters[i]);
        }
    }

    /// <summary>
    /// Problem 3: count the ways to climb 's' stairs taking 1, 2, or 3 steps at a time.
    /// </summary>
    public static decimal CountWaysToClimb(int s, Dictionary<int, decimal>? remember = null)
    {
        // Base Cases
        if (s == 0)
            return 0;
        if (s == 1)
            return 1;
        if (s == 2)
            return 2;
        if (s == 3)
            return 4;

        // The first call won't have a dictionary yet, so we create one. Every
        // recursive call after that shares this same dictionary, which is the
        // whole point: results get cached for everyone.
        remember ??= new Dictionary<int, decimal>();

        // If we've already worked out this staircase size, just reuse the answer.
        // Without this check the function recomputes the same sub-problems over
        // and over, which is exponential and way too slow for s = 100.
        if (remember.TryGetValue(s, out decimal cached))
            return cached;

        // Same formula as before, but now we pass 'remember' along so the
        // recursive calls can read from and write to the shared cache.
        decimal ways = CountWaysToClimb(s - 1, remember)
                     + CountWaysToClimb(s - 2, remember)
                     + CountWaysToClimb(s - 3, remember);

        // Save it before returning so we never have to calculate it again.
        // With the cache, each value of s is computed once, so it's O(n).
        remember[s] = ways;
        return ways;
    }

    /// <summary>
    /// Problem 4: add every binary string that matches a pattern containing '*' wildcards.
    /// </summary>
    public static void WildcardBinary(string pattern, List<string> results)
    {
        // Find the first wildcard. IndexOf returns -1 when there isn't one.
        int star = pattern.IndexOf('*');

        // No wildcards left means the pattern is already a plain binary string,
        // so it's a valid result. This also handles the empty string, which
        // correctly gives back a single "".
        if (star == -1)
        {
            results.Add(pattern);
            return;
        }

        // Replace that one wildcard with '0' and then with '1', and recurse on
        // each version. Every call removes one wildcard, so the problem shrinks
        // each time, and a pattern with k stars ends up with 2^k results.
        string before = pattern[..star];
        string after = pattern[(star + 1)..];

        WildcardBinary(before + "0" + after, results);
        WildcardBinary(before + "1" + after, results);
    }

    /// <summary>
    /// Problem 5: add every path from (0,0) to the end square of the maze to results.
    /// </summary>
    public static void SolveMaze(List<string> results, Maze maze, int x = 0, int y = 0, List<ValueTuple<int, int>>? currPath = null)
    {
        // If this is the first time running the function, then we need
        // to initialize the currPath list.
        if (currPath == null) {
            currPath = new List<ValueTuple<int, int>>();
        }

        // Step onto this square by adding it to the path. This matters for more
        // than bookkeeping: IsValidMove checks currPath to stop us from walking
        // in circles, so the square has to be on the list before we look around.
        currPath.Add((x, y));

        if (maze.IsEnd(x, y))
        {
            // We made it. Save a snapshot of the path as a string. We can't just
            // store the list itself because we're about to keep mutating it.
            results.Add(currPath.AsString());
        }
        else
        {
            // Not at the end yet, so try all four directions. IsValidMove already
            // rules out walls, out-of-bounds squares, and squares on this path.
            // We don't stop at the first solution because the goal is ALL paths.
            if (maze.IsValidMove(currPath, x + 1, y))
                SolveMaze(results, maze, x + 1, y, currPath);
            if (maze.IsValidMove(currPath, x - 1, y))
                SolveMaze(results, maze, x - 1, y, currPath);
            if (maze.IsValidMove(currPath, x, y + 1))
                SolveMaze(results, maze, x, y + 1, currPath);
            if (maze.IsValidMove(currPath, x, y - 1))
                SolveMaze(results, maze, x, y - 1, currPath);
        }

        // Backtrack: remove this square so the caller can try other routes. The
        // list is shared across every call, so if we skipped this, a dead-end
        // would leave junk behind and block valid paths later on.
        currPath.RemoveAt(currPath.Count - 1);
    }
}