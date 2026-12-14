using System.Numerics;

namespace Bulls_and_Cows.Optimization;

// число, подготвено за бързо сравнение: цифрите му са записани като битове
public readonly struct CodedNumber
{
    private readonly int _positions; // цифрите по позиции, по 4 бита за всяка цифра
    private readonly int _digitMask; // бит d е 1, ако цифрата d се среща в числото (0-9)
    private readonly int _length; // брой цифри

    public CodedNumber(string number)
    {
        _length = number.Length;
        _positions = 0;
        _digitMask = 0;

        for (int i = 0; i < number.Length; i++)
        {
            int digit = number[i] - '0'; // символът става цифра
            _positions |= digit << (4 * i); // записва цифрата в 4-те бита на позиция i
            _digitMask |= 1 << digit; // отбелязва, че цифрата присъства
        }
    }

    // връща броя на биковете и кравите според сравнението на числата
    public (int bulls, int cows) Compare(CodedNumber other)
    {
        // XOR дава нули там, където цифрите на една позиция съвпадат
        int difference = _positions ^ other._positions;
        // двете измествания събират 4-те бита на всяка цифра в най-ниския ѝ бит
        difference |= difference >> 1;
        difference |= difference >> 2;

        // 0x111111 взема най-ниския бит на всяка от 6-те позиции (затова най-много 6 цифри)
        // биковете са позициите, които не се различават
        int bulls = _length - BitOperations.PopCount((uint)(difference & 0x111111));
        // общите цифри минус биковете са кравите
        int cows = BitOperations.PopCount((uint)(_digitMask & other._digitMask)) - bulls;

        return (bulls, cows);
    }

    // кодира всички числа от списъка
    public static CodedNumber[] Encode(IReadOnlyList<string> numbers)
    {
        var result = new CodedNumber[numbers.Count];

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = new CodedNumber(numbers[i]);
        }

        return result;
    }
}