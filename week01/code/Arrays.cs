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
