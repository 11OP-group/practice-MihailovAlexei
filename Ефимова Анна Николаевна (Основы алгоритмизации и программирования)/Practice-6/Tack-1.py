pulse = int(input("Введите пульс: "))
pressure = int(input("Введите давление (верхнее): "))
temperature = int(input("Введите температуру: "))


if (36 < temperature < 37 and 110 < pressure < 130 and 60 < pulse < 100):
    print("Категория А - ГОДЕН")
elif (35 < temperature < 38 or 105 < pressure < 140 or 55 < pulse < 110):
    print("Категория Б - ГОДЕН")
else:
    print("На медобследование")