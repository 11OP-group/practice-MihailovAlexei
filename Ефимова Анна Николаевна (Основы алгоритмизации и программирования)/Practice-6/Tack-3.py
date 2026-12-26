square_1_x = int(input("Введите номер первой клетки по вертикали: "))
square_1_y = int(input("Введите номер первой клетки по горизонтали: "))
square_2_x = int(input("Введите номер второй клетки по вертикали: "))
square_2_y = int(input("Введите номер второй клетки по горизонтали: "))

if ((square_1_y + square_1_x)%2 == (square_2_y + square_2_x)%2):
    print("YES")
else:
    print("NO")