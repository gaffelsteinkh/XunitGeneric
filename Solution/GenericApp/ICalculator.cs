using System;

namespace GenericApp;

public interface ICalculator<T>
{
    public T Add(T n1, T n2);
    public T Sub(T n1, T n2);
    public T Mul(T n1, T n2);
    public T Div(T n1, T n2);
}
