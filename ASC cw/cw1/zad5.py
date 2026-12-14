# Zaproponuj możliwie najefektywniejszy algorytm rozwiązujący problem wyznaczania ostatniej
# cyfry w wartości n-tej liczby Fibonacciego (Fn) dla danej wartości n. Określ pesymistyczną
# złożoność czasową swojego rozwiązania.

def last_digit_fibonaci(n):
    n %= 60
    a = 1
    b = 1
    c = 1
    if n < 1:
        return 0
    if n < 3:
        return 1
    for i in range(2,n):
        c = (a + b)%10
        a = b
        b = c
    return c
print(last_digit_fibonaci(0))
print(last_digit_fibonaci(1))
print(last_digit_fibonaci(2))
print(last_digit_fibonaci(3))
print(last_digit_fibonaci(4))
print(last_digit_fibonaci(5))
print(last_digit_fibonaci(6))