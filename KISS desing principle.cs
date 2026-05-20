using System;

//KISS  -> keep it simple 

//KISS violate 
int GetEvenNumbersSum(int[] numbers)
{
    int sum = 0;
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] % 2 == 0 && numbers[i] > 0)
        {
            sum += numbers[i];
        }
    }
    return sum;
}
// Good
//KISS use 
int GetEvenNumbersSum2(int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        if (number % 2 == 0)
        {
            sum += number;
        }
    }
    return sum;
}


