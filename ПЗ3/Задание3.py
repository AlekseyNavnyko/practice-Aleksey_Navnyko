try:
    num1 = input("Введите первое число:")
    num2 = input("Введите второе число:")

    int_num1 = int(num1)
    int_num2 = int(num2)

    summa = num1 + num2
    print(summa)

except Exception:
    print("Обработка исключения: ValueError. Вы ввели не корретные значения для чисел.")
