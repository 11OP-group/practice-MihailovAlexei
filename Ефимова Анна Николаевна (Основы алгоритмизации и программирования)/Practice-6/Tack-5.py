from math import fabs

square_1_y = int(input("Введите номер первой клетки по вертикали: "))
square_1_x = int(input("Введите номер первой клетки по горизонтали: "))
square_2_y = int(input("Введите номер второй клетки по вертикали: "))
square_2_x = int(input("Введите номер второй клетки по горизонтали: "))


if (fabs(square_1_x-square_2_x) == fabs(square_1_y-square_2_y) or square_1_x == square_2_x or square_1_y == square_2_y):
    print("YES")
else:
    print("NO")