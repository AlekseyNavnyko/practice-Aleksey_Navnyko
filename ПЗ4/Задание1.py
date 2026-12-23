import math

# Принимаем на вход вещественное число
x = float(input("Введите вещественное число:"))

# Вычисления
pol_chisla = math.floor(x)
potolok_chisla = math.ceil(x)
#print(pol_chisla, potolok_chisla)

summa = pol_chisla + potolok_chisla

print("Пол числа:", pol_chisla, "\nПотолок числа:", potolok_chisla, "\nСумма:", summa)
