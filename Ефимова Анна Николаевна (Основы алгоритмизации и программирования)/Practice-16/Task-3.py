spisok_a = set(input('Введите имена файлов на Основном сервере: ').split(' '))
spisok_b = set(input('Введите имена файлов на Резервном списке: ').split(' '))

x = spisok_a.intersection(spisok_b)

sord_spisok = sorted(x)

print(*sord_spisok, sep=' ')

y = spisok_a - spisok_b

sord_spisok = sorted(y)

print(*sord_spisok, sep=' ')

