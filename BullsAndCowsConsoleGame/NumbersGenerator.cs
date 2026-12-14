using Bulls_and_Cows.Contracts;

namespace Bulls_and_Cows;

public class NumbersGenerator : INumbersGenerator // генерира всички числа с дадена дължина, с различни цифри и без водеща нула
{
    public int MaxLength => 6; // максимална дължина на числото, допустимо за играта
    public bool TryGenerateNumbers(int numLength, out List<string> numbers) // метод за генериране на числа с определена дължина
    {
        numbers = new List<string>();

        if (numLength < 1 || numLength > MaxLength) // ако дължината на числото е извън допустимите граници, връща false
        {
            return false;
        }

        bool[] used = new bool[10]; // масив за проверка на използваните цифри
        char[] current = new char[numLength]; // масив за текущото генерирано число

        Build(0, current, used, numbers); // рекурсивен метод за генериране на всички възможни числа с уникални цифри

        return true; // връща true, ако числата са успешно генерирани
    }

    private void Build(int position, char[] current, bool[] used, List<string> numbers)
    {
        if (position == current.Length) // всички позиции за числото са запълнени, така че числото е генерирано
        {
            numbers.Add(new string(current)); // добавяне на генерираното число към списъка с числа
            return;
        }

        int firstDigit = position == 0 ? 1 : 0; // първата позиция не може да бъде 0, затова започваме от 1, а за останалите позиции можем да започнем от 0
        for (int digit = firstDigit; digit <= 9; digit++)
        {
            if (used[digit])
            {
                continue; // пропускаме цифрите, които вече са използвани в текущото число
            }

            used[digit] = true;
            current[position] = (char)('0' + digit);
            Build(position + 1, current, used, numbers); // запълва следващата позиция
            used[digit] = false; // освобождаваме цифрата за следващите числа
        }
    }
}
