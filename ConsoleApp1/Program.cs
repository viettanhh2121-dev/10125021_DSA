for (int i = 0; i < a.Length - 1; i++)
{
    int min = i;                         

    for (int j = i + 1; j < a.Length; j++)
        if (a[j] < a[min])
            min = j;

    if (min != i)                        
    {
        int temp = a[i];
        a[i] = a[min];
        a[min] = temp;
    }
}