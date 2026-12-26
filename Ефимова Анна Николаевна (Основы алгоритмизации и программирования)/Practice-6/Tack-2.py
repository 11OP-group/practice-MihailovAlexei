number = int(input("Введите номер кармана: "))

if (1 <= number <= 10 and 19 <= number <= 28):
    if (number%2 == 0):
        print("Карман красный")
    else:
        print("Карман черный")
elif (11 <= number <= 18 and 29 <= number <= 36):
    if (number%2 == 0):
        print("Карман красный")
    else:
        print("Карман черный")
elif (number == 0):
    print("Карман зёленый")
else:
    print("Карман с таким номером нету")
     