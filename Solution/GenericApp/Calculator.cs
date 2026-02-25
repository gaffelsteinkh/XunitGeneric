using System.Numerics;

namespace GenericApp;

public class Calculator<T> : ICalculator<T> where T : INumber<T>
{
    public T Add(T n1, T n2) => n1 + n2;
    public T Mul(T n1, T n2) => n1 * n2;
    public T Sub(T n1, T n2) => n1 - n2;
    public T Div(T n1, T n2)
    {
        if (n2 == T.Zero)
        {
            throw new DivideByZeroException("Cant divide by 0");
        }
        else
        {
            return n1 / n2;
        }
    }
 
}