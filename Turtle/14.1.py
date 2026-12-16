##################################################
# Подключаемый модуль
import turtle

##################################################
# Функция rectangle
def rectangle(width, height):
    turtle.forward(width)

    turtle.left(90)
    turtle.forward(height)

    turtle.left(90)
    turtle.forward(width)

    turtle.left(90)
    turtle.forward(height)

##################################################
# Основная часть программы
rectangle(200, 50)

##################################################
# Не закрывать окно
turtle.done()
