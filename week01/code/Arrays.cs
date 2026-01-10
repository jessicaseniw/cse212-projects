public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  
    /// For example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  
    /// Assume that length is a positive integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // PLAN:
        // 1. Create a double array with a size equal to the parameter 'length'.
        // 2. Use a loop (for) to go through each position in the array.
        // 3. For each position, calculate the multiple:
        //      - The first value should be 'number'.
        //      - The second value should be 'number * 2'.
        //      - The third value should be 'number * 3', and so on.
        // 4. Store each calculated value in the correct position of the array.
        // 5. Return the filled array.

        // 1. Create the array
        double[] result = new double[length];

        // 2. Loop through the array
        for (int i = 0; i < length; i++)
        {
            // 3. Calculate the multiple
            // (i + 1) ensures we start with the first multiple
            result[i] = number * (i + 1);
        }

        // 5. Return the filled array
        return result;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // PLAN:
        // 1. Get the total number of elements in the list.
        // 2. Copy the last 'amount' elements using GetRange.
        // 3. Copy the remaining elements from the beginning of the list.
        // 4. Clear the original list.
        // 5. Add the last part first (rotated to the front).
        // 6. Add the remaining elements after that.
        // 7. The original list is now rotated to the right.

        // 1. Get the size of the list
        int count = data.Count;

        // 2. Get the last 'amount' elements
        List<int> lastPart = data.GetRange(count - amount, amount);

        // 3. Get the first part of the list
        List<int> firstPart = data.GetRange(0, count - amount);

        // 4. Clear the original list
        data.Clear();

        // 5. Add the rotated part to the front
        data.AddRange(lastPart);

        // 6. Add the remaining elements
        data.AddRange(firstPart);
    }
}
