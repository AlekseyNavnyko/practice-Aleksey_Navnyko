import turtle

##################################################
# turtle.forward(50)
# turtle.left(45)
#
# turtle.forward(50)
# turtle.left(45)
#
# turtle.forward(50)
# turtle.left(45)
#
# turtle.forward(50)

##################################################
# turtle.forward(100)
# turtle.setheading(90)
#
# turtle.forward(100)
# turtle.setheading(180)
#
# turtle.forward(100)
# turtle.setheading(270)
#
# turtle.forward(100)

##################################################
# print(turtle.heading())
# #turtle.setheading(270)
# #print(turtle.heading())

##################################################
# turtle.shape('square')
# turtle.forward(100)
# turtle.setheading(90)
#
# turtle.shape('arrow')
# turtle.forward(100)
# turtle.setheading(180)
#
# turtle.shape('turtle')
# turtle.forward(100)
# turtle.setheading(270)
#
# turtle.shape('circle')
# turtle.forward(100)

##################################################
# картинка находится в той же папке, что и исполняеммая программа
#picture_path = 'rocketship.gif'
picture_path = 'rocketship.png'
turtle.Screen().addshape(picture_path)
turtle.shape(picture_path)

for _ in range(4):
    turtle.forward(150)
    turtle.left(90)

##################################################
turtle.done()
