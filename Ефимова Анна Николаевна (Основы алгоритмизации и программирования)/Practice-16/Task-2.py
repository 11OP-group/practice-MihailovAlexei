allowed_IDs = set(input('Заполните базу данных: ').split(' '))

incoming_IDs = input('Введите разрешенные идентификаторы: ').split(' ')

for i in incoming_IDs:
    if i in allowed_IDs:
        print("OK")
    else:
        allowed_IDs.add(i)
        print("ADDED")